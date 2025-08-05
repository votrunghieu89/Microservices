
using Consul;

namespace NotificationService.Services
{
    public class RegisterConsul : IHostedService
    {
        private readonly IConfiguration _configuration;
        private readonly IConsulClient _consulClient;
        private string _registrationId;
        public RegisterConsul(IConfiguration configuration, IConsulClient consulClient)
        {
            _configuration = configuration;
            _consulClient = consulClient;
        }
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            var Id = _configuration["Menu:ID"];
            var Name = _configuration["Menu:Name"];
            var Address = _configuration["Menu:Address"];
            var Port = int.Parse(_configuration["Menu:Port"]);
            var register = new AgentServiceRegistration
            {
                ID = Id,
                Name = Name,
                Address = Address,
                Port = Port
            };
            _registrationId = register.ID;
            await _consulClient.Agent.ServiceRegister(register, cancellationToken);
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(_registrationId))
            {
                await _consulClient.Agent.ServiceDeregister(_registrationId, cancellationToken);
            }
        }
    }
}
