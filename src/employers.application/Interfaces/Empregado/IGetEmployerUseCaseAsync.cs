using System.Threading;
using System.Threading.Tasks;
using employers.domain.Entities;
using employers.domain.Entities.Employee;

namespace employers.application.Interfaces.Empregado;

public interface IGetEmployerUseCaseAsync
{
    Task<EmployeeResponse> RunAsync(Pagination pagination, CancellationToken cancellationToken);
}