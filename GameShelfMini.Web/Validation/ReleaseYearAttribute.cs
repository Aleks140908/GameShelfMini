using System.ComponentModel.DataAnnotations;

namespace GameShelfMini.Web.Validation
{
    public class ReleaseYearAttribute : ValidationAttribute
    {
        public int MinYear { get; }

        public ReleaseYearAttribute(int minYear)
        {
            MinYear = minYear;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not int year)
            {
                return new ValidationResult("Годината на излизане е невалидна.");
            }

            var currentYear = DateTime.Now.Year;

            if (year < MinYear || year > currentYear)
            {
                return new ValidationResult(
                    $"Годината на излизане трябва да е между {MinYear} и {currentYear}.");
            }

            return ValidationResult.Success;
        }
    }
}
