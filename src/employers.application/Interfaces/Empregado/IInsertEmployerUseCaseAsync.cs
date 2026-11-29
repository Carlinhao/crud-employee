using System.Threading.Tasks;
using employers.domain.Requests;

namespace employers.application.Interfaces.Empregado;

public interface IInsertEmployerUseCaseAsync
{
    Task<int?> RunAsync(EmployerRequest request);
}