using ListService.DAL;
using ListService.DTO;
using ListService.Model;

namespace ListService.Repositories
{
    public class ListRepository : IlistRepository
    {
        private readonly ListDAL _listDAL;
        public ListRepository(ListDAL listDAL)
        {
            _listDAL = listDAL;
        }
        public async Task<bool> AddListAsync(ListDTO list)
        {
            return await _listDAL.AddListAsync(list);
        }
        public async Task<List<ListModel>> GetAllListsAsync(int userId)
        {
            return await _listDAL.GetAllListsAsync(userId);
        }
        public async Task<bool> UpdateListAsync(ListModel list)
        {
            return await _listDAL.UpdateListAsync(list);
        }
        public async Task<bool> DeleteListAsync(int listId)
        {
            return await _listDAL.DeleteListAsync(listId);
        }
        public async Task<List<ListModel>> GetAll()
        {
            return await _listDAL.GetAll();
        }
    }
}
