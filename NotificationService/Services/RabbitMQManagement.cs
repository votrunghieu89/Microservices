using Microsoft.Extensions.Options;
using NotificationService.DAL;
using NotificationService.Model;

namespace NotificationService.Services
{
    public class RabbitMQManagement
    {
        private readonly List<RabbitMQDAL> _consumers = new();
        public RabbitMQManagement(IOptions<RBMQModel> config, GmailSender gmailSender)
        {
            _consumers.Add(new RabbitMQDAL(config, "expired-list-queue", gmailSender));
        }
        public void StartAll()
        {
            foreach (var consumer in _consumers)
            {
                consumer.StartConsuming();
            }
        }
    }
}
