using ListService.DTO;
using ListService.Model;
using Microsoft.Data.SqlClient;

namespace ListService.DAL
{
    public class ListDAL
    {
        private readonly string _connectionString;
        private readonly ILogger<ListDAL> _logger;
        public ListDAL(IConfiguration configuration, ILogger<ListDAL> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _logger = logger;
        }

        public async Task<bool> AddListAsync(ListDTO list)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"INSERT INTO ListToDo (ListTittle, ListDescription, IsDone, ExpriteTime, UserId)
                             VALUES (@ListTittle, @ListDescription, @IsDone, @ExpriteTime, @UserId)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ListTittle", list.ListTittle);
                        command.Parameters.AddWithValue("@ListDescription", list.ListDescription);
                        command.Parameters.AddWithValue("@IsDone", list.IsDone);
                        command.Parameters.AddWithValue("@ExpriteTime", list.ExpriteTime);
                        command.Parameters.AddWithValue("@UserId", list.UserId);

                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding list.");
                return false;
            }
        }
        public async Task<List<ListModel>> GetAllListsAsync(int userId)
        {
            var lists = new List<ListModel>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"SELECT ListID, ListTittle, ListDescription, IsDone, ExpriteTime, UserId 
                             FROM ListToDo WHERE UserId = @UserId";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                lists.Add(new ListModel
                                {
                                    ListID = reader.GetInt32(reader.GetOrdinal("ListID")),
                                    ListTittle = reader.GetString(reader.GetOrdinal("ListTittle")),
                                    ListDescription = reader.GetString(reader.GetOrdinal("ListDescription")),
                                    IsDone = reader.GetBoolean(reader.GetOrdinal("IsDone")),
                                    ExpriteTime = reader.GetDateTime(reader.GetOrdinal("ExpriteTime")),
                                    UserId = reader.GetInt32(reader.GetOrdinal("UserId"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving lists.");
            }
            return lists;
        }
        public async Task<bool> UpdateListAsync(ListModel list)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"UPDATE ListToDo 
                             SET ListTittle = @ListTittle, 
                                 ListDescription = @ListDescription, 
                                 IsDone = @IsDone, 
                                 ExpriteTime = @ExpriteTime 
                             WHERE ListID = @ListID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ListTittle", list.ListTittle);
                        command.Parameters.AddWithValue("@ListDescription", list.ListDescription);
                        command.Parameters.AddWithValue("@IsDone", list.IsDone);
                        command.Parameters.AddWithValue("@ExpriteTime", list.ExpriteTime);
                        command.Parameters.AddWithValue("@ListID", list.ListID);

                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating list.");
                return false;
            }
        }
        public async Task<bool> DeleteListAsync(int listId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"DELETE FROM ListToDo WHERE ListID = @ListID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ListID", listId);
                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting list.");
                return false;
            }
        }

        public async Task<List<ListModel>> GetAll()
        {
            List<ListModel> lists = new List<ListModel>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"SELECT ListID, ListTittle, ListDescription, IsDone, ExpriteTime, UserId 
                             FROM ListToDo";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                lists.Add(new ListModel
                                {
                                    ListID = reader.GetInt32(reader.GetOrdinal("ListID")),
                                    ListTittle = reader.GetString(reader.GetOrdinal("ListTittle")),
                                    ListDescription = reader.GetString(reader.GetOrdinal("ListDescription")),
                                    IsDone = reader.GetBoolean(reader.GetOrdinal("IsDone")),
                                    ExpriteTime = reader.GetDateTime(reader.GetOrdinal("ExpriteTime")),
                                    UserId = reader.GetInt32(reader.GetOrdinal("UserId"))
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving lists.");
            }
            return lists;
        }

    }
}
