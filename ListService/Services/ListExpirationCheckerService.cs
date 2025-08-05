using ListService.DAL;
using ListService.Model;
using ListService.Repositories;
using System.Text.Json;

namespace ListService.Services
{
    public class ListExpirationCheckerService
    {
        private readonly IlistRepository _listRepository;
        private readonly ILogger<ListExpirationCheckerService> _logger;
        private readonly RabbitMQDAL _rbqm;

        public ListExpirationCheckerService(IlistRepository listRepository, ILogger<ListExpirationCheckerService> logger, RabbitMQDAL rbqm)
        {
            _listRepository = listRepository;
            _logger = logger;
            _rbqm = rbqm;
        }

        public async Task CheckAndSendExpiredListsAsync()
        {
            try
            {
                List<ListModel> lists = await _listRepository.GetAll(); 
                var expiredLists = lists.Where(l => l.ExpriteTime < DateTime.UtcNow && !l.IsDone == false).ToList();
                foreach (var list in expiredLists)
                {
                    ListModel listModel = new ListModel
                    {
                        ListID = list.ListID,
                        ListTittle = list.ListTittle,
                        ListDescription = list.ListDescription,
                        IsDone = list.IsDone,
                        ExpriteTime = list.ExpriteTime,
                        UserId = list.UserId
                    };
                    string json = JsonSerializer.Serialize(listModel);
                    _logger.LogInformation($"List expired: {list.ListTittle} (ID: {list.ListID})");
                    _rbqm.SendMessage(json);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking for expired lists.");
            }
        }
    }
}
