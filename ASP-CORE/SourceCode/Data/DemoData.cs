using Microsoft.EntityFrameworkCore;
using MvcMovie_Core.Models;
namespace MvcMovie_Core.Data;
public static class DemoData
{
    public static async Task InitializeAsync(ApplicationDbContext db)
    {
        if (!await db.Genres.AnyAsync())
        {
            db.Genres.AddRange(new Genre { Name="Viễn tưởng" }, new Genre { Name="Phiêu lưu" }, new Genre { Name="Tình cảm" });
            await db.SaveChangesAsync();
        }
        if (await db.Movies.AnyAsync()) return;
        var genres = await db.Genres.OrderBy(x=>x.ID).ToListAsync();
        var data = new (string Title,string Summary,decimal Price,double Rated,int Genre,string Poster)[]
        {
            ("Chuyến tàu ngân hà","Hành trình xuyên không gian tìm hành tinh mới.",89000,4.8,0,"galaxy"),
            ("Bí mật rừng xanh","Hai người bạn khám phá một khu rừng cổ bí ẩn.",69000,4.6,1,"forest"),
            ("Mùa hè trở lại","Câu chuyện thanh xuân và những lời hứa ở thị trấn ven biển.",59000,4.5,2,"summer"),
            ("Thành phố ánh sáng","Một kỹ sư giải mã tín hiệu bí ẩn từ thành phố tương lai.",99000,4.9,0,"city"),
            ("Hải trình phương Nam","Thủy thủ trẻ đi tìm hòn đảo chưa được ghi trên bản đồ.",79000,4.7,1,"ocean"),
            ("Một ngày mưa","Hai người xa lạ gặp lại nhau giữa những cơn mưa Sài Gòn.",55000,4.4,2,"rain")
        };
        foreach (var item in data)
        {
            var id=genres[item.Genre % genres.Count].ID;
            db.Movies.Add(new Movie { Title=item.Title, Summary=item.Summary, Price=item.Price, Rated=item.Rated,
                GenreID=id, Genre=id.ToString(), ReleaseDate=DateTime.Today.AddDays(30+item.Genre*10),
                PicturePath="/images/"+item.Poster+".jpg" });
        }
        await db.SaveChangesAsync();
    }
}
