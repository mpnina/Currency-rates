using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    public class ExchangeRate : IValidatableObject
    {
        public int Id { get; set; }

        public int Year { get; set; }

        [Range(1, 12)]
        public int Month { get; set; }

        [Range(0.000001, double.MaxValue)]
        public decimal AvgRate { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var currentYear = DateTime.UtcNow.Year;
            if (Year < 2023 || Year > currentYear)
            {yield return new ValidationResult(
                    $"Year must be between 2023 and {currentYear}",
                    new[] { nameof(Year) }
                );
            }
        }
    }
}
