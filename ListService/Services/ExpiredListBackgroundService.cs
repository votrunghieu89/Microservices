    using ListService.Services;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    public class ExpiredListBackgroundService : BackgroundService
    {
        private readonly ILogger<ExpiredListBackgroundService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public ExpiredListBackgroundService(ILogger<ExpiredListBackgroundService> logger,
                                            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Expired list checker started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var listChecker = scope.ServiceProvider.GetRequiredService<ListExpirationCheckerService>(); // Replace with your class

                        await listChecker.CheckAndSendExpiredListsAsync();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred in background task.");
                }

                await Task.Delay(TimeSpan.FromHours(6), stoppingToken); // chạy mỗi 5 phút
            }
        }
    }
