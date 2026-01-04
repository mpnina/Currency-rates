using System.Net.Http;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Backend.Services
{
    public class ExchangeRateApiService
    {
        private readonly HttpClient _http;
        private readonly ILogger<ExchangeRateApiService> _logger;
        private readonly string _apiKey;

        public ExchangeRateApiService(
            HttpClient http,
            IConfiguration config,
            ILogger<ExchangeRateApiService> logger)
        {
            _http = CreateHttpClient();
            _logger = logger;
            _apiKey = GetApiKey(config);
        }

        public async Task<decimal?> GetAverageRateAsync(int year, int month)
        {
            var (start, end) = GetMonthRange(year, month);
            var url = BuildUrl(start, end);
            _logger.LogInformation("Calling CurrencyAPI: {Url}", url);
            var response = await SendRequestAsync(url);
            if (response == null)
                return null;
            return await ParseAverageRateAsync(response);
        }

        private static string GetApiKey(IConfiguration config)
        {
            return config["CurrencyApi:ApiKey"]
                   ?? throw new Exception("CurrencyAPI key missing");
        }
        private static HttpClient CreateHttpClient()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    (_, _, _, _) => true
            };

            return new HttpClient(handler);
        }

        private static (DateTime start, DateTime end) GetMonthRange(int year, int month)
        {
            var start = new DateTime(year, month, 1);
            var end = start.AddMonths(1).AddDays(-1);
            return (start, end);
        }

        private string BuildUrl(DateTime start, DateTime end)
        {
            return
                $"https://api.currencyapi.com/v3/range" +
                $"?apikey={_apiKey}" +
                $"&base_currency=USD" +
                $"&currencies=ILS" +
                $"&start_date={start:yyyy-MM-dd}" +
                $"&end_date={end:yyyy-MM-dd}";
        }

        private async Task<HttpResponseMessage?> SendRequestAsync(string url)
        {
            var response = await _http.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "Failed API request. Status Code: {StatusCode}",
                    response.StatusCode
                );
                return null;
            }
            return response;
        }

        private static async Task<decimal?> ParseAverageRateAsync(HttpResponseMessage response)
        {
            using var stream = await response.Content.ReadAsStreamAsync();
            using var json = await JsonDocument.ParseAsync(stream);
            var values = json.RootElement
                .GetProperty("data")
                .EnumerateArray()
                .Select(x => x.GetProperty("value").GetDecimal());
            return values.Any() ? values.Average() : null;
        }
    }
}
