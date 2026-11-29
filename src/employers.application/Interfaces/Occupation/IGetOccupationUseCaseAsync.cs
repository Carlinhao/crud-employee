using System.Threading.Tasks;
using employers.domain.Responses;

namespace employers.application.Interfaces.Occupation;

public interface IGetOccupationUseCaseAsync
{
    Task<ResultResponse> RunAsync();
}