using System.Threading.Tasks;
using employers.domain.Requests;

namespace employers.application.Interfaces.Departament;

public interface IInsertDepartmentUseCaseAsync
{
    Task<int?> RunAsync(DepartmentRequest departmentRequest);
}