using System.Text;
using System.Text.Json;
using Emp.Web.Core;
using Emp.Web.Core.Dtos;
using Emp.Web.Core.Mapping;
using Emp.Web.ViewModels;

namespace Emp.Web.Clients;

public class EmployeeHttp : IEmployeeHttp
{
    private readonly HttpClient _httpClient;

    public EmployeeHttp(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("Employee");
    }

    public async Task<EmployeeViewModel?> GetByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"/api/v1/employer/{id}");
        if (!response.IsSuccessStatusCode)
            return default;

        var employeeData = JsonSerializer.Deserialize<EmployeeViewModelDto>(await response.Content.ReadAsStringAsync());
        return employeeData?.EmployeeViewModelDtoToEmployeeViewModel();
    }

    public async Task<EmployeesViewModel> GetAllAsync(PaginationViewModel pagination)
    {
        var results = new EmployeesViewModel();
        var query = MountQueryString(pagination);
        var response = await _httpClient.GetAsync($"/api/v1/employer{query}");
        if (!response.IsSuccessStatusCode)
            return results;

        var employeeData = JsonSerializer.Deserialize<Root>(await response.Content.ReadAsStringAsync());

        results.Employes = employeeData?.Employees?.Select(emp => emp.EmployeeViewModelDtoToEmployeeViewModel());
        results.Pagination = employeeData?.Pagination?.PaginationToPaginationViewModel();
        return results;
    }

    public async Task PostAsync(EmployeeViewModel employee)
    {
        var content = new StringContent(JsonSerializer.Serialize(employee), Encoding.UTF8, "application/json");
        var result = await _httpClient.PostAsync("/api/v1/employer", content);
        result.EnsureSuccessStatusCode();
    }

    public async Task PutAsync(EmployeeViewModel employee)
    {
        var content = new StringContent(JsonSerializer.Serialize(employee), Encoding.UTF8, "application/json");
        var result = await _httpClient.PutAsync($"/api/v1/employer/", content);
        result.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var result = await _httpClient.DeleteAsync($"/api/v1/employer/{id}");
        
        if (!result.IsSuccessStatusCode)
            throw new Exception("Delete Failed");
    }

    private string MountQueryString(PaginationViewModel pagination)
    {
        var query = new StringBuilder("?");

        if (pagination.PageSize > 0)
            query.Append($"pageSize={pagination.PageSize}");
        if (pagination.PageNumber > 0)
            query.Append($"{(pagination.PageSize > 0 ? "&" : "")}pageNumber={pagination.PageNumber}");

        return query.Length > 1 ? query.ToString() : string.Empty;
    }
}