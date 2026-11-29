using Emp.Web.Core.Dtos;
using Emp.Web.ViewModels;

namespace Emp.Web.Core.Mapping;

public static class EmployeeMapp
{
    public static EmployeeViewModel EmployeeViewModelDtoToEmployeeViewModel(
        this EmployeeViewModelDto employeeViewModelDto)
    {
        return new EmployeeViewModel
        {
            Name = employeeViewModelDto.Name!,
            Id = employeeViewModelDto.Id,
            IdDepartment = employeeViewModelDto.IdDepartament,
            IdOccupation = employeeViewModelDto.IdOccupation,
            Gender = employeeViewModelDto.Gender,
            Active = employeeViewModelDto.Active
        };
    }

    public static PaginationViewModel PaginationToPaginationViewModel(
        this Pagination paginationViewModel)
    {
        return new PaginationViewModel
        {
            PageNumber = paginationViewModel.PageNumber,
            PageSize = paginationViewModel.PageSize,
            TotalCount = paginationViewModel.TotalCount,
            TotalPages = paginationViewModel.TotalPages
        };
    }
}