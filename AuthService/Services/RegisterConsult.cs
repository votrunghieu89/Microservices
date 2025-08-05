

using Consul;
using Microsoft.Extensions.Configuration;

namespace AuthService.Services
{
    public class RegisterConsult : IHostedService
    {
        private readonly IConfiguration _configuration;
        private readonly IConsulClient _consulClient;
        private string _registrationId;
        public RegisterConsult(IConfiguration configuration, IConsulClient consulClient)
        {
            _configuration = configuration;
            _consulClient = consulClient;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            var id = _configuration["Menu:ID"];
            var name = _configuration["Menu:Name"];
            var address = _configuration["Menu:Address"];
            var port = int.Parse(_configuration["Menu:Port"]);

            var registration = new AgentServiceRegistration
            {
                ID = id,
                Name = name,
                Address = address,
                Port = port
            };
            _registrationId = registration.ID;
            await _consulClient.Agent.ServiceRegister(registration, cancellationToken);
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            if(!string.IsNullOrEmpty(_registrationId))
            {
                await _consulClient.Agent.ServiceDeregister(_registrationId, cancellationToken);
            }
        }
    }
}
