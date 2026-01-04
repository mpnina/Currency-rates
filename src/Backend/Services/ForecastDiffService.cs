using Backend.Data;
using Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services
{
    public class ForecastDiffService
    {
        private readonly AppDbContext _db;
        public ForecastDiffService(AppDbContext db)
        {_db = db;}
        public async Task<ForecastDiffResponse> BuildAsync()
        {
            var rates = await LoadOrderedRatesAsync();
            var rows = BuildRows(rates);
            var response = new ForecastDiffResponse
            {
                Rows = rows,
                ThreeMonthAvgDiff = CalculateThreeMonthAvgDiff(rows),
                ProductMatrix = CalculateProductMatrix(rows)
            };

            return response;
        }

        private async Task<List<ExchangeRate>> LoadOrderedRatesAsync()
        {
            return await _db.ExchangeRates
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();
        }

        private List<ForecastDiffDto> BuildRows(List<ExchangeRate> data)
        {
            var rows = new List<ForecastDiffDto>();
            for (int i = 3; i < data.Count; i++)
            {rows.Add(BuildRow(data, i));}
            return rows;
        }
        private ForecastDiffDto BuildRow(List<ExchangeRate> data, int index)
        {
            var prev3Avg = CalculatePreviousThreeAverage(data, index);
            var current = data[index];
            return new ForecastDiffDto
            {
                Year = current.Year,
                Month = current.Month,
                AvgRate = current.AvgRate,
                Forecast = prev3Avg,
                Diff = current.AvgRate - prev3Avg
            };
        }

        private decimal CalculatePreviousThreeAverage(List<ExchangeRate> data, int index)
        {
            return data
                .Skip(index - 3)
                .Take(3)
                .Average(x => x.AvgRate);
        }
        private List<decimal> CalculateThreeMonthAvgDiff(List<ForecastDiffDto> rows)
        {
            var result = new List<decimal>();
            for (int i = 0; i + 2 < rows.Count; i += 3)
            {result.Add(CalculateBlockAverage(rows, i));}
            return result;
        }
        private decimal CalculateBlockAverage(List<ForecastDiffDto> rows, int start)
        {
            return rows
                .Skip(start)
                .Take(3)
                .Average(x => x.Diff);
        }

        private List<List<decimal>> CalculateProductMatrix(List<ForecastDiffDto> rows)
        {
            var forecastMatrix = BuildForecastRowMatrix(rows);
            var diffMatrix = BuildDiffColumnMatrix(rows);
            var product = MultiplyMatrices(forecastMatrix, diffMatrix);
            return ToJagged(product);
        }
        private decimal[,] BuildForecastRowMatrix(List<ForecastDiffDto> rows)
        {
            var matrix = new decimal[1, rows.Count];
            for (int i = 0; i < rows.Count; i++)
                matrix[0, i] = rows[i].Forecast;
            return matrix;
        }
        private decimal[,] BuildDiffColumnMatrix(List<ForecastDiffDto> rows)
        {
            var matrix = new decimal[rows.Count, 1];
            for (int i = 0; i < rows.Count; i++)
                matrix[i, 0] = rows[i].Diff;
            return matrix;
        }
        private decimal[,] MultiplyMatrices(decimal[,] a, decimal[,] b)
        {
            ValidateMatrixSizes(a, b);
            var result = new decimal[a.GetLength(0), b.GetLength(1)];
            for (int i = 0; i < a.GetLength(0); i++)
                for (int j = 0; j < b.GetLength(1); j++)
                    for (int k = 0; k < a.GetLength(1); k++)
                        result[i, j] += a[i, k] * b[k, j];
            return result;
        }

        private void ValidateMatrixSizes(decimal[,] a, decimal[,] b)
        {
            if (a.GetLength(1) != b.GetLength(0))
                throw new InvalidOperationException("Matrix size mismatch");
        }

        private List<List<decimal>> ToJagged(decimal[,] matrix)
        {
            var rows = matrix.GetLength(0);
            var cols = matrix.GetLength(1);
            var result = new List<List<decimal>>(rows);
            for (int i = 0; i < rows; i++)
            {
                var row = new List<decimal>(cols);
                for (int j = 0; j < cols; j++)
                    row.Add(matrix[i, j]);
                result.Add(row);
            }
            return result;
        }
    }
}

