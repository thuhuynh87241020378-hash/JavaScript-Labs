using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MvcMovie_Core.Models;
namespace MvcMovie_Core.Data;
public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<HoaDon> HoaDons { get; set; }
    public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
    public DbSet<ShippingDetail> ShippingDetails { get; set; }
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Movie>().HasOne(x=>x.GenreObj).WithMany(x=>x.Movies).HasForeignKey(x=>x.GenreID).OnDelete(DeleteBehavior.Restrict);
        b.Entity<HoaDon>().HasMany(x=>x.ChiTietHoaDons).WithOne(x=>x.HoaDonObj).HasForeignKey(x=>x.MaHoaDon);
        b.Entity<ChiTietHoaDon>().HasOne(x=>x.MovieObj).WithMany().HasForeignKey(x=>x.MaMovie).OnDelete(DeleteBehavior.Restrict);
        b.Entity<HoaDon>().HasOne(x=>x.ShippingDetail).WithOne(x=>x.HoaDon).HasForeignKey<ShippingDetail>(x=>x.MaHoaDon);
        b.Entity<Genre>().HasIndex(x=>x.Name).IsUnique();
    }
}
