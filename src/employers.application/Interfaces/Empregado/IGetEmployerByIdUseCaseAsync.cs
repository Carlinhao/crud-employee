using System.Threading.Tasks;
using employers.domain.Entities.Employee;

namespace employers.application.Interfaces.Empregado;

public interface IGetEmployerByIdUseCaseAsync
{
    Task<EmployeeEntity> RunAsync(int id);
}