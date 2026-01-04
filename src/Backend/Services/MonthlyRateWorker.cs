namespace Backend.Services
{
    public class MonthlyRateWorker : BackgroundService
    {
        private readonly ILogger<MonthlyRateWorker> _logger;
        private readonly IServiceProvider _services;
        public MonthlyRateWorker(IServiceProvider services, ILogger<MonthlyRateWorker> logger)
        {
            _services = services;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.UtcNow;
                if (now.Day == 1)
                {
                    using var scope = _services.CreateScope();
                    var updater = scope.ServiceProvider.GetRequiredService<ExchangeRateUpdateService>();
                    await updater.UpdatePreviousMonthAsync();
                }
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }
    }
}
