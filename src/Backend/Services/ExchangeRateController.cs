using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class ExchangeRateController
    {
        private readonly AppDbContext _db;

        public ExchangeRateController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<ExchangeRate>> GetAllAsync()
        {
            return await _db.ExchangeRates.ToListAsync();
        }

        public async Task<ExchangeRate> SearchAsync(int year, int month)
        {
            return await _db.ExchangeRates
                .FirstOrDefaultAsync(x => x.Year == year && x.Month == month);
        }

        public async Task<List<ExchangeRate>> GetSortedAsync(string sortBy, string order)
        {
            IQueryable<ExchangeRate> query = _db.ExchangeRates;
            if (sortBy != "month" && sortBy != "average_rate")
            {
                throw new ArgumentException("invalid sortBy parameter. Allowed values are 'month' or 'average_rate'");
            }

            if (order != "asc" && order != "desc")
            {
                throw new ArgumentException("invalid order parameter. Allowed values are 'asc' or 'desc'");
            }
            query = sortBy switch
            {
                "month" => order == "asc"
                    ? query.OrderBy(x => x.Year).ThenBy(x => x.Month)
                    : query.OrderByDescending(x => x.Year).ThenByDescending(x => x.Month),

                "average_rate" => order == "asc"
                    ? query.OrderBy(x => x.AvgRate)
                    : query.OrderByDescending(x => x.AvgRate),

                _ => query
            };

            return await query.ToListAsync();
        }
    }
}
