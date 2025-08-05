using ListService.DTO;
using ListService.Model;

namespace ListService.Repositories
{
    public interface  IlistRepository
    {
        Task<bool> AddListAsync(ListDTO list);
        Task<List<ListModel>> GetAllListsAsync(int userId);
        Task<bool> UpdateListAsync(ListModel list);
        Task<bool> DeleteListAsync(int listId);
        Task<List<ListModel>> GetAll();
    }
}
