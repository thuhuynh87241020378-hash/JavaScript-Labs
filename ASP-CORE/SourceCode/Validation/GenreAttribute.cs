using System.ComponentModel.DataAnnotations;
using MvcMovie_Core.Data;
namespace MvcMovie_Core.Validation;
public class GenreAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext context)
    {
        if (value == null || !int.TryParse(value.ToString(), out var id))
            return new ValidationResult("Vui lòng chọn thể loại hợp lệ.");
        var db = context.GetService(typeof(ApplicationDbContext)) as ApplicationDbContext;
        return db != null && db.Genres.Any(g => g.ID == id)
            ? ValidationResult.Success : new ValidationResult("Thể loại không tồn tại.");
    }
}
