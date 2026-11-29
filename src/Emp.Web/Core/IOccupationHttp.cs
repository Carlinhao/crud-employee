using Emp.Web.ViewModels;

namespace Emp.Web.Core;

public interface IOccupationHttp
{
    Task<OccupationViewModel> GetByIdAsync(int id);
    Task<List<OccupationViewModel>> GetAllAsync();
    Task PostAsync(OccupationViewModel employee);
    Task PutAsync(OccupationViewModel employee);
    Task DeleteAsync(int id);
}