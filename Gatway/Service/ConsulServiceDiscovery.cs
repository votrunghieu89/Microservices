using Consul;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Yarp.ReverseProxy.Configuration;

// Tạo alias rõ ràng để tránh bị ambiguous
using YarpRouteConfig = Yarp.ReverseProxy.Configuration.RouteConfig;
using YarpClusterConfig = Yarp.ReverseProxy.Configuration.ClusterConfig;
using YarpDestinationConfig = Yarp.ReverseProxy.Configuration.DestinationConfig;

namespace Gateway.Service
{
    public class ConsulServiceDiscovery : IProxyConfigProvider, IHostedService
    {
        private readonly ILogger<ConsulServiceDiscovery> _logger;
        private readonly IConsulClient _consulClient;
        private readonly IConfiguration _configuration;
        private InMemoryConfigProvider _configProvider;
        private Timer _timer;

        public ConsulServiceDiscovery(
            ILogger<ConsulServiceDiscovery> logger,
            IConsulClient consulClient,
            IConfiguration configuration)
        {
            _logger = logger;
            _consulClient = consulClient;
            _configuration = configuration;
            // Khởi tạo config rỗng ban đầu
            _configProvider = new InMemoryConfigProvider(new List<YarpRouteConfig>(), new List<YarpClusterConfig>());
        }

        public IProxyConfig GetConfig() => _configProvider.GetConfig();

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(async _ => await UpdateConfigAsync(), null, TimeSpan.Zero, TimeSpan.FromHours(2));
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Dispose();
            return Task.CompletedTask;
        }

        private async Task UpdateConfigAsync()
        {
            try
            {
                var proxySection = _configuration.GetSection("ReverseProxy");
                var routes = proxySection.GetSection("Routes").GetChildren(); // lấy danh sách Route từ appsettings {auth-route,..}
                var clusters = proxySection.GetSection("Clusters").GetChildren();

                var newRoutes = new List<YarpRouteConfig>();
                var newClusters = new List<YarpClusterConfig>();
                // Duyệt qua cấu hình Route trong appsettings
                foreach (var route in routes)
                {
                    newRoutes.Add(new YarpRouteConfig
                    {
                        RouteId = route.Key, // key = auth-route
                        ClusterId = route.GetValue<string>("ClusterId"), // value = auth-cluster
                        Match = new RouteMatch
                        {
                            Path = route.GetSection("Match").GetValue<string>("Path")
                        },
                        Transforms = route.GetSection("Transforms").Get<List<Dictionary<string, string>>>()
                    });
                }
                // Duyệt qua Cluster để lấy danh sách instance từ Consul
                foreach (var cluster in clusters)
                {
                    var serviceName = cluster.GetSection("ServiceDiscovery").GetValue<string>("ServiceName");
                    var consulServices = await _consulClient.Health.Service(serviceName, "", true); // true để lấy tất cả các instance, kể cả những instance không healthy từ COnsul web
                    
                    var destinations = new Dictionary<string, YarpDestinationConfig>();

                    foreach (var instance in consulServices.Response)
                    {
                        var serviceNameFromConsul = instance.Service.Service;
                        var address = $"http://{instance.Service.Address}:{instance.Service.Port}";
                        Console.WriteLine($"Tên dịch vụ: {serviceNameFromConsul}");
                        Console.WriteLine($"Địa chỉ dịch vụ: {address}"); // In ra địa chỉ dịch vụ để kiểm tra // In ra địa chỉ dịch vụ để kiểm tra
                        destinations[instance.Service.ID] = new YarpDestinationConfig
                        {
                            Address = address
                        };
                       
                    }

                    newClusters.Add(new YarpClusterConfig
                    {
                        ClusterId = cluster.Key,
                        Destinations = destinations
                    });
                }
                // Cập nhật lại config provider mới
                _configProvider = new InMemoryConfigProvider(newRoutes, newClusters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi cập nhật cấu hình từ Consul.");
            }
        }
    }
}
