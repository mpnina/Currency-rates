namespace Backend.Services
{
    public class DataSeeder
    {
        private readonly AppDbContext _db;
        public DataSeeder(AppDbContext db){_db = db;}
        public async Task SeedDataAsync()
        {
            var exchangeRates = new List<ExchangeRate>
            {
                new ExchangeRate { Year = 2023, Month = 1, AvgRate = 3.4453M },
                new ExchangeRate { Year = 2023, Month = 2, AvgRate = 3.5432M },
                new ExchangeRate { Year = 2023, Month = 3, AvgRate = 3.6200M },
                new ExchangeRate { Year = 2023, Month = 4, AvgRate = 3.6384M },
                new ExchangeRate { Year = 2023, Month = 5, AvgRate = 3.6601M },
                new ExchangeRate { Year = 2023, Month = 6, AvgRate = 3.6446M },
                new ExchangeRate { Year = 2023, Month = 7, AvgRate = 3.6684M },
                new ExchangeRate { Year = 2023, Month = 8, AvgRate = 3.7459M },
                new ExchangeRate { Year = 2023, Month = 9, AvgRate = 3.8202M },
                new ExchangeRate { Year = 2023, Month = 10, AvgRate = 3.9783M },
                new ExchangeRate { Year = 2023, Month = 11, AvgRate = 3.8058M },
                new ExchangeRate { Year = 2023, Month = 12, AvgRate = 3.6710M },
                new ExchangeRate { Year = 2024, Month = 1, AvgRate = 3.7133M },
                new ExchangeRate { Year = 2024, Month = 2, AvgRate = 3.6459M },
                new ExchangeRate { Year = 2024, Month = 3, AvgRate = 3.6278M },
                new ExchangeRate { Year = 2024, Month = 4, AvgRate = 3.7433M },
                new ExchangeRate { Year = 2024, Month = 5, AvgRate = 3.7075M },
                new ExchangeRate { Year = 2024, Month = 6, AvgRate = 3.7247M },
                new ExchangeRate { Year = 2024, Month = 7, AvgRate = 3.6814M },
                new ExchangeRate { Year = 2024, Month = 8, AvgRate = 3.7318M },
                new ExchangeRate { Year = 2024, Month = 9, AvgRate = 3.7328M },
                new ExchangeRate { Year = 2024, Month = 10, AvgRate = 3.7516M },
                new ExchangeRate { Year = 2024, Month = 11, AvgRate = 3.7188M },
                new ExchangeRate { Year = 2024, Month = 12, AvgRate = 3.6177M },
                new ExchangeRate { Year = 2025, Month = 1, AvgRate = 3.6153M },
                new ExchangeRate { Year = 2025, Month = 2, AvgRate = 3.5678M },
                new ExchangeRate { Year = 2025, Month = 3, AvgRate = 3.6551M },
                new ExchangeRate { Year = 2025, Month = 4, AvgRate = 3.6975M },
                new ExchangeRate { Year = 2025, Month = 5, AvgRate = 3.5627M },
                new ExchangeRate { Year = 2025, Month = 6, AvgRate = 3.4826M },
                new ExchangeRate { Year = 2025, Month = 7, AvgRate = 3.3522M },
                new ExchangeRate { Year = 2025, Month = 8, AvgRate = 3.3958M },
                new ExchangeRate { Year = 2025, Month = 9, AvgRate = 3.3432M },
                new ExchangeRate { Year = 2025, Month = 10, AvgRate = 3.2806M },
                new ExchangeRate { Year = 2025, Month = 11, AvgRate = 3.2548M }
            };

            foreach (var exchangeRate in exchangeRates)
            {
                var exists = await _db.ExchangeRates.AnyAsync(x => x.Year == exchangeRate.Year && x.Month == exchangeRate.Month);
                if (!exists)
                {
                _db.ExchangeRates.Add(exchangeRate);
                }
            }
            await _db.SaveChangesAsync();
        }
    }
}
