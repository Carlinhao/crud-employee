using Emp.Web.ViewModels;

namespace Emp.Web.Core;

public interface IDepartmentHttp
{
    Task<DepartmentViewModel> GetByIdAsync(int id);
    Task<List<DepartmentViewModel>> GetAllAsync();
    Task PostAsync(DepartmentViewModel employee);
    Task PutAsync(DepartmentViewModel employee);
    Task DeleteAsync(int id);
}