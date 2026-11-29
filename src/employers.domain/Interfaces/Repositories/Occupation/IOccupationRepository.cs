using System.Threading.Tasks;
using employers.domain.Requests;
using employers.domain.Responses;

namespace employers.domain.Interfaces.Repositories.Occupation;

public interface IOccupationRepository
{
    Task<ResultResponse> GetAllAsync();
    Task<ResultResponse> UpdateAsync(OccupationUpdateRequest request);
    Task<ResultResponse> InsertAsync(OccupationRequest request);
}