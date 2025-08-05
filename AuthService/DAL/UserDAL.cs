using AuthService.Model;
using Microsoft.Data.SqlClient;

namespace AuthService.DAL
{
    public class UserDAL
    {
        private readonly string _connectionString;
        private readonly ILogger<UserDAL> _logger;
        public UserDAL(IConfiguration configuration, ILogger<UserDAL> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _logger = logger;
        }

        //Task<UsersModel> RegisterAsync(UsersModel user);
        //Task<UsersModel> LoginAsync(string userName, string password);
        //Task<bool> UserExistsAsync(string userName);
        //Task<UsersModel> GetUserByIdAsync(int userId);
        //Task<UsersModel> UpdateUserAsync(UsersModel user);
        //Task<bool> DeleteUserAsync(int userId);
        //UserName = userName;
        //    Password = password;
        //    Email = email
        public async Task<bool> UserExistsAsync(string userName)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"SELECT COUNT(1) FROM Users WHERE UserName = @UserName";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", userName);
                        int count = (int)await command.ExecuteScalarAsync();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if user exists.");
                return false;
            }
        }
        public async Task<UsersModel> LoginAsync(UsersModel user)
        {
            UsersModel usersModel = null;
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"SELECT UserID, Email FROM Users WHERE UserName = @UserName AND Password = @Password";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", user.UserName);
                        command.Parameters.AddWithValue("@Password", user.Password);
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usersModel.Email = reader.GetString(reader.GetOrdinal("Email"));
                                usersModel.UserId = reader.GetInt32(reader.GetOrdinal("UserID"));
                                return user;
                            }
                            else
                            {
                                return null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login.");
                return null;
            }
        }
        public async Task<bool> RegisterAsync(UsersModel user)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"Insert into Users (UserName, Password, Email) INTO VALUES (@UserName, @Password, @Email)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserName", user.UserName);
                        command.Parameters.AddWithValue("@Password", user.Password);
                        command.Parameters.AddWithValue("@Email", user.Email);
                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        if (rowsAffected > 0)
                        {
                            return true;
                        }
                        else
                        {
                            _logger.LogWarning("No rows affected during registration.");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration.");
                return false;
            }

        }

        public async Task<UsersModel> GetUserByEmailAsync(string email)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"SELECT UserID, UserName, Email FROM Users WHERE Email = @Email";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                return new UsersModel
                                {
                                    UserId = reader.GetInt32(reader.GetOrdinal("UserID")),
                                    UserName = reader.GetString(reader.GetOrdinal("UserName")),
                                    Email = reader.GetString(reader.GetOrdinal("Email"))
                                };
                            }
                            else
                            {
                                return null;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user by email.");
                return null;
            }

        }
    }
}
