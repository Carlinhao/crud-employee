using System.Text.Json;
using Emp.Web.Core;
using Emp.Web.ViewModels;

namespace Emp.Web.Clients;

public class OccupationHttp(IHttpClientFactory httpClientFactory) : IOccupationHttp
{
    private readonly HttpClient _client = httpClientFactory.CreateClient("Occupation");
    
    public Task<OccupationViewModel> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<List<OccupationViewModel>> GetAllAsync()
    {
        var result = await _client.GetAsync("api/v1/occupation");
        if (!result.IsSuccessStatusCode)
            return [];
        var payload = await result.Content.ReadAsStringAsync();
        var response = JsonSerializer.Deserialize<Data<List<OccupationViewModel>>>(payload);
        return response!.Value!;
    }

    public Task PostAsync(OccupationViewModel employee)
    {
        throw new NotImplementedException();
    }

    public Task PutAsync(OccupationViewModel employee)
    {
        throw new NotImplementedException();
    }

    public Task DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }
}