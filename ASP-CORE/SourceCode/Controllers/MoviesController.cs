using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text;
using MvcMovie_Core.Data;
using MvcMovie_Core.Extension;
using MvcMovie_Core.Models;
namespace MvcMovie_Core.Controllers;

public class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _config;
    public MoviesController(ApplicationDbContext context,IWebHostEnvironment env,IConfiguration config)
    { _context=context; _env=env; _config=config; }
    private void GenreOptions(int? id=null)=>ViewData["GenreID"]=new SelectList(_context.Genres.OrderBy(g=>g.Name),"ID","Name",id);
    public async Task<IActionResult> Index(string search,int? genreID)
    {
        var query=_context.Movies.Include(x=>x.GenreObj).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) query=query.Where(x=>x.Title.Contains(search));
        if (genreID.HasValue) query=query.Where(x=>x.GenreID==genreID);
        GenreOptions(genreID); ViewData["Search"]=search;
        return View(await query.OrderBy(x=>x.Title).ToListAsync());
    }
    public async Task<IActionResult> Details(int id)
    {
        var movie=await _context.Movies.Include(x=>x.GenreObj).FirstOrDefaultAsync(x=>x.ID==id);
        return movie==null?NotFound():View(movie);
    }
    [Authorize]
    public IActionResult Create(){GenreOptions();return View(new Movie{ReleaseDate=DateTime.Today.AddDays(1),Rated=4,Price=5000});}
    [Authorize,HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Summary,ReleaseDate,GenreID,Price,Rated,PictureUpload")] Movie movie)
    {
        if (ModelState.IsValid)
        {
            var path=await SaveImageAsync(movie.PictureUpload);
            if (ModelState.IsValid)
            {
                movie.Genre=movie.GenreID.ToString(); movie.PicturePath=path??"/images/no-image.jpg";
                _context.Movies.Add(movie);await _context.SaveChangesAsync();return RedirectToAction(nameof(Index));
            }
        }
        GenreOptions(movie.GenreID);return View(movie);
    }
    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var movie=await _context.Movies.FindAsync(id);if(movie==null)return NotFound();
        GenreOptions(movie.GenreID);return View(movie);
    }
    [Authorize,HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,[Bind("ID,Title,Summary,ReleaseDate,GenreID,Price,Rated,PictureUpload")] Movie movie)
    {
        if(id!=movie.ID)return NotFound();
        var original=await _context.Movies.FindAsync(id);if(original==null)return NotFound();
        if(ModelState.IsValid)
        {
            var path=await SaveImageAsync(movie.PictureUpload);
            if(ModelState.IsValid)
            {
                original.Title=movie.Title;original.Summary=movie.Summary;original.ReleaseDate=movie.ReleaseDate;
                original.GenreID=movie.GenreID;original.Genre=movie.GenreID.ToString();original.Price=movie.Price;original.Rated=movie.Rated;
                original.PicturePath=path??original.PicturePath??"/images/no-image.jpg";
                try{await _context.SaveChangesAsync();}catch(DbUpdateConcurrencyException){return Conflict();}
                return RedirectToAction(nameof(Index));
            }
        }
        movie.PicturePath=original.PicturePath;GenreOptions(movie.GenreID);return View(movie);
    }
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var movie=await _context.Movies.Include(x=>x.GenreObj).FirstOrDefaultAsync(x=>x.ID==id);
        return movie==null?NotFound():View(movie);
    }
    [Authorize,HttpPost,ActionName("Delete"),ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie=await _context.Movies.FindAsync(id);if(movie==null)return NotFound();
        if(await _context.ChiTietHoaDons.AnyAsync(x=>x.MaMovie==id))
        {
            TempData["Error"]="Phim đã có trong đơn hàng, không thể xóa.";return RedirectToAction(nameof(Index));
        }
        _context.Movies.Remove(movie);await _context.SaveChangesAsync();return RedirectToAction(nameof(Index));
    }
    private async Task<string> SaveImageAsync(IFormFile file)
    {
        if(file==null||file.Length==0)return null;
        var ext=Path.GetExtension(file.FileName).ToLowerInvariant();
        if(file.Length>5*1024*1024||!new[]{".jpg",".jpeg",".png",".gif",".webp"}.Contains(ext))
        {
            ModelState.AddModelError(nameof(Movie.PictureUpload),"Chỉ nhận JPG, PNG, GIF, WebP tối đa 5 MB.");return null;
        }
        var header=new byte[12]; using(var input=file.OpenReadStream()) { var read=await input.ReadAsync(header);
            var valid=ext switch {
                ".jpg" or ".jpeg"=>read>=3&&header[0]==0xff&&header[1]==0xd8&&header[2]==0xff,
                ".png"=>read>=8&&header.Take(8).SequenceEqual(new byte[]{137,80,78,71,13,10,26,10}),
                ".gif"=>read>=6&&Encoding.ASCII.GetString(header,0,6) is "GIF87a" or "GIF89a",
                ".webp"=>read>=12&&Encoding.ASCII.GetString(header,0,4)=="RIFF"&&Encoding.ASCII.GetString(header,8,4)=="WEBP",
                _=>false};
            if(!valid){ModelState.AddModelError(nameof(Movie.PictureUpload),"Tệp không đúng định dạng ảnh.");return null;}
        }
        var folder=Path.Combine(_env.WebRootPath,"images");Directory.CreateDirectory(folder);
        var fileName=Guid.NewGuid().ToString("N")+ext;
        await using var stream=System.IO.File.Create(Path.Combine(folder,fileName));
        await file.CopyToAsync(stream);return "/images/"+fileName;
    }
    private Cart GetCart()=>HttpContext.Session.Get<Cart>("HoaDon");
    private void SaveCart(Cart cart)=>HttpContext.Session.Set("HoaDon",cart);
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(int id)
    {
        var movie=await _context.Movies.FindAsync(id);if(movie==null)return NotFound();
        var cart=GetCart();var item=cart.Items.FirstOrDefault(x=>x.MovieID==id);
        if(item==null)cart.Items.Add(new CartItem{MovieID=id,Title=movie.Title,PicturePath=movie.PicturePath,Price=movie.Price,Quantity=1});
        else item.Quantity=Math.Min(item.Quantity+1,99);
        SaveCart(cart);return RedirectToAction(nameof(Cart));
    }
    public IActionResult Cart()=>View("AddToCart",GetCart());
    [HttpPost,ValidateAntiForgeryToken]
    public IActionResult UpdateCart(int id,int quantity)
    {
        var cart=GetCart();var item=cart.Items.FirstOrDefault(x=>x.MovieID==id);
        if(item!=null){if(quantity<=0)cart.Items.Remove(item);else item.Quantity=Math.Min(quantity,99);}
        SaveCart(cart);return RedirectToAction(nameof(Cart));
    }
    [HttpPost,ValidateAntiForgeryToken]
    public IActionResult RemoveFromCart(int maMovies)
    {
        var cart=GetCart();cart.Items.RemoveAll(x=>x.MovieID==maMovies);SaveCart(cart);return RedirectToAction(nameof(Cart));
    }
    public IActionResult Checkout()=>View(new ShippingDetail{ReleaseDate=DateTime.Today.AddDays(3)});
    [HttpPost,ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout([Bind("Name,Address,Email,Mobile")] ShippingDetail detail)
    {
        var cart=GetCart();
        if(cart.Count==0)ModelState.AddModelError("","Giỏ hàng đang trống.");
        var ids=cart.Items.Select(x=>x.MovieID).ToList();
        var movies=await _context.Movies.Where(x=>ids.Contains(x.ID)).ToDictionaryAsync(x=>x.ID);
        if(cart.Items.Any(x=>!movies.ContainsKey(x.MovieID)||x.Quantity is <1 or >99))
            ModelState.AddModelError("","Một hoặc nhiều phim không còn hợp lệ. Vui lòng cập nhật giỏ hàng.");
        if(!ModelState.IsValid)return View(detail);
        var order=new HoaDon{NgayLap=DateTime.Now, UserId=User.FindFirstValue(ClaimTypes.NameIdentifier),ShippingDetail=detail};
        detail.ReleaseDate=DateTime.Today.AddDays(3);
        foreach(var x in cart.Items)
        {
            var movie=movies[x.MovieID];
            order.ChiTietHoaDons.Add(new ChiTietHoaDon{MaMovie=x.MovieID,SoLuong=x.Quantity,DonGia=movie.Price});
        }
        order.TongTien=order.ChiTietHoaDons.Sum(x=>x.DonGia*x.SoLuong);
        _context.HoaDons.Add(order);await _context.SaveChangesAsync();
        HttpContext.Session.Remove("HoaDon");
        var enc=(string s)=>System.Net.WebUtility.HtmlEncode(s??"");
        var body=new StringBuilder($"<h2>Đơn hàng #{order.MaHoaDon}</h2><ul>");
        foreach(var x in order.ChiTietHoaDons)body.Append($"<li>{x.SoLuong} × {enc(movies[x.MaMovie].Title)}: {x.DonGia*x.SoLuong:N0} đ</li>");
        body.Append($"</ul><p>Tổng tiền: {order.TongTien:N0} đ</p><p>Giao tới: {enc(detail.Name)}<br/>{enc(detail.Address)}<br/>{enc(detail.Mobile)}</p>");
        var gmail=_config["Email:Address"];
        var sent=await EmailServiceNew.SendMailGoogleSmtp(gmail,detail.Email,"Đơn hàng mới - CinemaBox",body.ToString(),gmail,_config["Email:AppPassword"]);
        TempData["OrderId"]=order.MaHoaDon;TempData["EmailSent"]=sent;
        return RedirectToAction(nameof(CheckoutCompleted));
    }
    public IActionResult CheckoutCompleted()=>View();
}
