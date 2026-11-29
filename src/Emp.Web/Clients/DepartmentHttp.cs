using System.Text.Json;
using Emp.Web.Core;
using Emp.Web.ViewModels;

namespace Emp.Web.Clients;

public class DepartmentHttp(IHttpClientFactory httpClientFactory) : IDepartmentHttp
{
    private readonly HttpClient _httpClient = httpClientFactory.CreateClient("Department");
    
    public async Task<DepartmentViewModel> GetByIdAsync(int id)
    {
        var result = await _httpClient.GetAsync($"api/v1/department/{id}");
        var payload = await result.Content.ReadAsStringAsync();
        var response = JsonSerializer.Deserialize<DepartmentViewModel>(payload);
        return response!;
    }

    public async Task<List<DepartmentViewModel>> GetAllAsync()
    {
         var result = await _httpClient.GetAsync("api/v1/department");
         if(!result.IsSuccessStatusCode)
             return  [];
         var payload = await result.Content.ReadAsStringAsync();
         var response = JsonSerializer.Deserialize<List<DepartmentViewModel>>(payload);
         return response!;
    }

    public Task PostAsync(DepartmentViewModel employee)
    {
        throw new NotImplementedException();
    }

    public Task PutAsync(DepartmentViewModel employee)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }
}