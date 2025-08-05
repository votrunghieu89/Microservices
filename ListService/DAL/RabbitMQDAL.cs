
using ListService.Model;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace ListService.DAL
{
    public class RabbitMQDAL
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;

        public RabbitMQDAL(IOptions<RabbitMQSettings> options)
        {
            var settings = options.Value;

            var factory = new ConnectionFactory()
            {
                HostName = settings.HostName,
                Port = settings.Port,
                UserName = settings.UserName,
                Password = settings.Password,
                VirtualHost = settings.VirtualHost
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.QueueDeclare(queue: "expired-list-queue",
                                  durable: true,
                                  exclusive: false,
                                  autoDelete: false,
                                  arguments: null);
        }
        public void SendMessage(string message)
        {
            var body = System.Text.Encoding.UTF8.GetBytes(message);

            _channel.BasicPublish(exchange: "",
                                  routingKey: "expired-list-queue",
                                  basicProperties: null,
                                  body: body);
        }
        public QueueDeclareOk CheckQueueStatus(string queueName)
        {
            return _channel.QueueDeclarePassive(queueName);
        }
        // Nên có phương thức đóng connection khi không dùng nữa
        public void Close()
        {
            _channel?.Close();
            _connection?.Close();
        }
    }
}
