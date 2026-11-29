using Emp.Web.ViewModels;

namespace Emp.Web.Core;

public interface IEmployeeHttp
{
    Task<EmployeeViewModel> GetByIdAsync(int id);
    Task<EmployeesViewModel> GetAllAsync(PaginationViewModel pagination);
    Task PostAsync(EmployeeViewModel employee);
    Task PutAsync(EmployeeViewModel employee);
    Task DeleteAsync(int id);
}