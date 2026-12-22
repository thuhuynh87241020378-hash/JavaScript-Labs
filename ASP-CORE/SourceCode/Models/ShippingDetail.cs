using System.ComponentModel.DataAnnotations;
namespace MvcMovie_Core.Models;
public class ShippingDetail
{
    public int ID { get; set; }
    public int MaHoaDon { get; set; }
    public HoaDon HoaDon { get; set; }
    [Display(Name="Tên"), Required, StringLength(100)] public string Name { get; set; }
    [Display(Name="Địa chỉ"), Required, StringLength(300)] public string Address { get; set; }
    [Display(Name="Email"), Required, EmailAddress, StringLength(254)] public string Email { get; set; }
    [Display(Name="Số điện thoại"), Required, Phone, StringLength(20)] public string Mobile { get; set; }
    [Display(Name="Ngày giao"), DataType(DataType.Date)] public DateTime ReleaseDate { get; set; }
}
