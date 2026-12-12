using MadWin.Domain.DTOs.Users;
using MadWin.Domain.Entities.Users;
using MadWin.Domain.Lookups.Account;

namespace MadWin.Domain.Interfaces
{
    public interface IUserRepository:IGenericRepository<User>
    {
        Task<bool> IsExistCellPhoneAsync(string cellPhone);
        Task<bool> IsExistUserNameAsync(string userName);

        Task<int> GetUserIdByUserName(string userName);

        Task<UserInfoLookup> GetUserInfoByUserName(string userName);
        Task<User> GetUserByUserId(string userName);

        Task<User?> GetUserIdByUserId(int userId);

        Task<User?> GetUserByUsernameAsync(string username, string hashPassword);

        Task<User?> GetUserByUsernameAsync(string username);

        Task<string> GetCellPhoneByUserIdAsync(int userId);

        Task<UserForAdminViewModel> GetAllUsers(int pageId = 1, string filterFirstName = "");
        Task<EditUserViewModel> GetUserForShowEditModeAsync(int userId);
    }
}
