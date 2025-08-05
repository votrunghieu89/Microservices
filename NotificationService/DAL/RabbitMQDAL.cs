
using NotificationService.Model;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using NotificationService.Services;

namespace NotificationService.DAL
{
    public class RabbitMQDAL
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly string _queueName;
        private readonly GmailSender _gmailSender;
        public RabbitMQDAL(IOptions<RBMQModel> options, string queueName, GmailSender gmailSender)
        {
            _gmailSender = gmailSender;
            var settings = options.Value;

            var factory = new ConnectionFactory()
            {
                HostName = settings.HostName,
                Port = settings.Port,
                UserName = settings.UserName,
                Password = settings.Password,
                VirtualHost = settings.VirtualHost,
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
            _queueName = settings.QueueName;
        }
        public void StartConsuming()
        {
            var consumer = new EventingBasicConsumer(_channel);

            consumer.Received += (model, ea) =>
            {
                Task.Run(async () =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    MessageModel newMessage = System.Text.Json.JsonSerializer.Deserialize<MessageModel>(message);
                    Console.Write(newMessage);
                    try
                    {
                        string emailTo = "votrunghieu200489@gmail.com"; // xử lý sau
                        await _gmailSender.SendEmailAsync(emailTo, newMessage.ListTittle, newMessage.ListDescription);
                        _channel.BasicAck(ea.DeliveryTag, multiple: false);
                    }
                    catch (Exception ex)
                    {
                        _channel.BasicNack(ea.DeliveryTag, multiple: false, requeue: true);
                    }
                });
            };

            _channel.BasicConsume(
                queue: _queueName,
                autoAck: false,
                consumer: consumer
            );
        }


        // Nên có phương thức đóng connection khi không dùng nữa
        public void Close()
        {
            _channel?.Close();
            _connection?.Close();
        }
    }
}
