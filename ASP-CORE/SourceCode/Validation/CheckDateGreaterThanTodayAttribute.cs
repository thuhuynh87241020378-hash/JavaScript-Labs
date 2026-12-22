using System.ComponentModel.DataAnnotations;
namespace MvcMovie_Core.Validation;
public class CheckDateGreaterThanTodayAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext context)
    {
        if (value is DateTime date && date.Date >= DateTime.Today)
            return ValidationResult.Success;
        return new ValidationResult(ErrorMessage ?? "Ngày phát hành phải từ ngày hôm nay trở đi.");
    }
}
