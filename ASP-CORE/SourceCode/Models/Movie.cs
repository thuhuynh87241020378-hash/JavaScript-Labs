using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MvcMovie_Core.Validation;
namespace MvcMovie_Core.Models;

public class Movie
{
    public int ID { get; set; }
    [Display(Name = "Tiêu đề"), Required, StringLength(200, MinimumLength = 3)]
    public string Title { get; set; }
    [Display(Name = "Tóm tắt"), StringLength(int.MaxValue, MinimumLength = 3)]
    public string Summary { get; set; }
    [Display(Name = "Ngày phát hành"), DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [CheckDateGreaterThanToday]
    public DateTime ReleaseDate { get; set; }
    [StringLength(10)]
    public string Genre { get; set; }
    [Display(Name = "Thể loại"), Required, GenreAttribute, ForeignKey(nameof(GenreObj))]
    public int? GenreID { get; set; }
    public virtual Genre GenreObj { get; set; }
    [Display(Name = "Giá"), Range(typeof(decimal), "5000", "9999999999999999")]
    [DisplayFormat(DataFormatString = "{0:N0}")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }
    [Display(Name = "Xếp hạng"), Range(1.0, 5.0)]
    public double Rated { get; set; }
    public string PicturePath { get; set; }
    [NotMapped, Display(Name = "Hình ảnh")]
    public IFormFile PictureUpload { get; set; }
}
