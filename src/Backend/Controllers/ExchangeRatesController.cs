using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/rates")]
    public class ExchangeRatesController : ControllerBase
    {
        private readonly ExchangeRateController _ExchangeRateController;
        private readonly ForecastDiffService _forecastDiffService;

        public ExchangeRatesController(
            ExchangeRateController ExchangeRateController, 
            ForecastDiffService forecastDiffService)
        {
            _ExchangeRateController = ExchangeRateController;
            _forecastDiffService = forecastDiffService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var rates = await _ExchangeRateController.GetAllAsync();
                return Ok(rates);
            }
            catch
            {
                return StatusCode(500, new { error = "internal error" });
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(
            [FromQuery] string year,
            [FromQuery] string month)
        {
            try
            {
                if (string.IsNullOrEmpty(year) || string.IsNullOrEmpty(month))
                    return BadRequest(new { error = "missing parameters" });

                if (!int.TryParse(year, out int y) || !int.TryParse(month, out int m))
                    return BadRequest(new { error = "invalid parameters" });

                var data = await _ExchangeRateController.SearchAsync(y, m);
                return data != null ? Ok(data) : NotFound(new { error = "data not found" });
            }
            catch
            {
                return StatusCode(500, new { error = "internal error" });
            }
        }

        [HttpGet("sorted")]
        public async Task<IActionResult> GetSorted(
            [FromQuery] string sortBy = "month",
            [FromQuery] string order = "asc")
        {
            try
            
            {
                var result = await _ExchangeRateController.GetSortedAsync(sortBy, order);
                return Ok(result);
            }
            catch
            {
                return StatusCode(500, new { error = "internal error" });
            }
        }

        [HttpGet("forecast-diff-matrix")]
        public async Task<IActionResult> GetForecastDiffMatrix()
        {
            try
            {
                var data = await _forecastDiffService.BuildAsync();

                if (data == null)
                    return BadRequest(new { error = "not enough data" });

                return Ok(data);
            }
            catch
            {
                return StatusCode(500, new { error = "internal error" });
            }
        }
    }
}
