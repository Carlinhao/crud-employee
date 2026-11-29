using System.Threading.Tasks;
using employers.application.Interfaces.Occupation;
using employers.domain.Interfaces.Repositories;
using employers.domain.Responses;

namespace employers.application.UseCases.Occupation;

public class GetOccupationUseCaseAsync(IUnitOfWork unitOfWork) : IGetOccupationUseCaseAsync
{
    public async Task<ResultResponse> RunAsync()
    {
        return await unitOfWork.OccupationRepository.GetAllAsync();
    }
}