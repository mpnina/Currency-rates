namespace Backend.Models
{
    public class ForecastDiffDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal AvgRate { get; set; }
        public decimal Forecast { get; set; }
        public decimal Diff { get; set; }
    }

    public class ForecastDiffResponse
    {
        public List<ForecastDiffDto> Rows { get; set; } = new();
        public List<decimal> ThreeMonthAvgDiff { get; set; } = new();
        public List<List<decimal>> ProductMatrix { get; set; } = new();

    }
}
