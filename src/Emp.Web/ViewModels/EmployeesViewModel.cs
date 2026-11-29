namespace Emp.Web.ViewModels;

public class EmployeesViewModel
{
    public IEnumerable<EmployeeViewModel>? Employes { get; set; } = [];
    public PaginationViewModel? Pagination { get; set; } = new();
}