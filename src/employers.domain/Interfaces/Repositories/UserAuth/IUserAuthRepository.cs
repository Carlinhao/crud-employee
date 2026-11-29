using System.Threading.Tasks;
using employers.domain.Entities.UserAuth;
using employers.domain.UserAuth;

namespace employers.domain.Interfaces.Repositories.UserAuth;

public interface IUserAuthRepository
{
    Task<UserEntity> ValidateCredentials(UserInfoRequest userInfoRequest);
    Task<UserEntity> ValidateCredentials(string userName);
    Task RefresUserInfo(UserEntity request);
}