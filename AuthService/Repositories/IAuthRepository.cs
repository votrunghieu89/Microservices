using AuthService.Model;

namespace AuthService.Repositories
{
    public interface IAuthRepository
    {
        Task<bool> RegisterAsync(UsersModel user);
        Task<UsersModel> LoginAsync(UsersModel user);
        Task<bool> UserExistsAsync(string userName);
        Task<UsersModel> GetUserbyEmail(string email);
        //Task<UsersModel> GetUserByIdAsync(int userId);
        //Task<UsersModel> UpdateUserAsync(UsersModel user);
        //Task<bool> DeleteUserAsync(int userId);
    }
}
