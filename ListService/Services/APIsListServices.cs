using ListService.DTO;
using ListService.Model;
using ListService.Repositories;

namespace ListService.Services
{
    public class APIsListServices
    {
        private readonly IlistRepository _listRepository;
        private readonly ILogger<APIsListServices> _logger;
        public APIsListServices(IlistRepository listRepository, ILogger<APIsListServices> logger)
        {
            _listRepository = listRepository;
            _logger = logger;
        }
        public async Task<bool> AddListAsync(ListDTO list)
        {
            try
            {
                if (list == null || string.IsNullOrEmpty(list.ListTittle) || list.UserId <= 0)
                {
                    _logger.LogWarning("Invalid list data provided.");
                    return false;
                }
                bool result = await _listRepository.AddListAsync(list);
                if (result)
                {
                    _logger.LogInformation("List added successfully: {ListTittle}", list.ListTittle);
                }
                else
                {
                    _logger.LogError("Failed to add list: {ListTittle}", list.ListTittle);
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding list: {ListTittle}", list.ListTittle);
                return false;
            }
        }
        public async Task<List<ListModel>> GetAllListsAsync(int userId)
        {
            try
            {
                if (userId <= 0)
                {
                    _logger.LogWarning("Invalid user ID provided.");
                    return new List<ListModel>();
                }
                List<ListModel> lists = await _listRepository.GetAllListsAsync(userId);
                if (lists == null || !lists.Any())
                {
                    _logger.LogInformation("No lists found for user ID: {UserId}", userId);
                }
                else
                {
                    _logger.LogInformation("Retrieved {Count} lists for user ID: {UserId}", lists.Count, userId);
                }
                return lists;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving lists for user ID: {UserId}", userId);
                return new List<ListModel>();
            }
        }
        public async Task<bool> UpdateListAsync(ListModel list)
        {
            try
            {
                if (list == null || list.ListID <= 0)
                {
                    _logger.LogWarning("Invalid list data provided for update.");
                    return false;
                }
                bool result = await _listRepository.UpdateListAsync(list);
                if (result)
                {
                    _logger.LogInformation("List updated successfully: {ListTittle}", list.ListTittle);
                }
                else
                {
                    _logger.LogError("Failed to update list: {ListTittle}", list.ListTittle);
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating list: {ListTittle}", list.ListTittle);
                return false;
            }
        }
        public async Task<bool> DeleteListAsync(int listId)
        {
            try
            {
                if (listId <= 0)
                {
                    _logger.LogWarning("Invalid list ID provided for deletion.");
                    return false;
                }
                bool result = await _listRepository.DeleteListAsync(listId);
                if (result)
                {
                    _logger.LogInformation("List deleted successfully: {ListId}", listId);
                }
                else
                {
                    _logger.LogError("Failed to delete list: {ListId}", listId);
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting list: {ListId}", listId);
                return false;
            }
        }
    }
}
