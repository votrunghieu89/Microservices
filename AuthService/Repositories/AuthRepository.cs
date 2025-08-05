using AuthService.DAL;
using AuthService.Model;

namespace AuthService.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly UserDAL _userDAL;
        public AuthRepository(UserDAL userDAL)
        {
            _userDAL = userDAL;
        }
        public Task<UsersModel> LoginAsync(UsersModel user)
        {
           return _userDAL.LoginAsync(user);
        }

        public Task<bool> RegisterAsync(UsersModel user)
        {
           return _userDAL.RegisterAsync(user);
        }

        public Task<bool> UserExistsAsync(string userName)
        {
            return _userDAL.UserExistsAsync(userName);
        }
        public Task<UsersModel> GetUserbyEmail(string email)
        {
            return _userDAL.GetUserByEmailAsync(email);
        }
    }
}
