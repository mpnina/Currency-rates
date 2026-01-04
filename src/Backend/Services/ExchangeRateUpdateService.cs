namespace Backend.Services
{
    public class ExchangeRateUpdateService
    {
        private readonly AppDbContext _db;
        private readonly ExchangeRateApiService _api;
        private readonly ILogger<ExchangeRateUpdateService> _logger;

        public ExchangeRateUpdateService(
            AppDbContext db,
            ExchangeRateApiService api,
            ILogger<ExchangeRateUpdateService> logger)
        {
            _db = db;
            _api = api;
            _logger = logger;
        }

        public async Task<bool> UpdatePreviousMonthAsync()
        {
            var (year, month) = GetPreviousMonth();
            if (await MonthAlreadyExistsAsync(year, month))
                return false;
            var avg = await FetchAverageAsync(year, month);
            if (!avg.HasValue)
                return false;
            await SaveAsync(year, month, avg.Value);
            return true;
        }
        private static (int year, int month) GetPreviousMonth()
        {
            var prev = DateTime.UtcNow.AddMonths(-1);
            return (prev.Year, prev.Month);
        }

        private async Task<bool> MonthAlreadyExistsAsync(int year, int month)
        {
            return await _db.ExchangeRates
                .AnyAsync(x => x.Year == year && x.Month == month);
        }
        private async Task<decimal?> FetchAverageAsync(int year, int month)
        {
            if (new DateTime(year, month, 1) > DateTime.UtcNow)
            {
                return null;
            }
            var avg = await _api.GetAverageRateAsync(year, month);
            if (!avg.HasValue)
            {
                _logger.LogWarning("No average rate found for {Year}-{Month}", year, month);
            }
            else
            {
                _logger.LogInformation("Average exchange rate for {Year}-{Month}: {Rate}", year, month, avg.Value);
            }
            return avg;
        }
        private async Task SaveAsync(int year, int month, decimal avg)
        {
            var entity = new ExchangeRate
            {
                Year = year,
                Month = month,
                AvgRate = avg
            };
            _db.ExchangeRates.Add(entity);
            await _db.SaveChangesAsync();
        }
    }
}