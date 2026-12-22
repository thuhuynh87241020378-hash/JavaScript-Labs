using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MvcMovie_Core.Data;
using MvcMovie_Core.Models;
namespace MvcMovie_Core.Controllers;

public class GenresController : Controller
{
    private readonly ApplicationDbContext _context;
    public GenresController(ApplicationDbContext context) => _context = context;
    public async Task<IActionResult> Index() => View(await _context.Genres.OrderBy(x => x.Name).ToListAsync());
    public async Task<IActionResult> Details(int id) { var g = await _context.Genres.Include(x => x.Movies).FirstOrDefaultAsync(x => x.ID == id); return g == null ? NotFound() : View(g); }
    [Authorize] public IActionResult Create() => View(new Genre());
    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name")] Genre genre)
    {
        if (!string.IsNullOrWhiteSpace(genre.Name) && await _context.Genres.AnyAsync(x => x.Name == genre.Name.Trim()))
            ModelState.AddModelError("Name", "Thể loại đã tồn tại.");
        if (!ModelState.IsValid) return View(genre);
        genre.Name = genre.Name.Trim(); _context.Genres.Add(genre); await _context.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
    [Authorize] public async Task<IActionResult> Edit(int id) { var g = await _context.Genres.FindAsync(id); return g == null ? NotFound() : View(g); }
    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ID,Name")] Genre genre)
    {
        if (id != genre.ID) return NotFound();
        var g = await _context.Genres.FindAsync(id); if (g == null) return NotFound();
        if (!string.IsNullOrWhiteSpace(genre.Name) && await _context.Genres.AnyAsync(x => x.ID != id && x.Name == genre.Name.Trim()))
            ModelState.AddModelError("Name", "Thể loại đã tồn tại.");
        if (!ModelState.IsValid) return View(genre);
        g.Name = genre.Name.Trim(); await _context.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
    [Authorize] public async Task<IActionResult> Delete(int id) { var g = await _context.Genres.FindAsync(id); return g == null ? NotFound() : View(g); }
    [Authorize, HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var g = await _context.Genres.FindAsync(id); if (g == null) return NotFound();
        if (await _context.Movies.AnyAsync(x => x.GenreID == id)) { TempData["Error"] = "Thể loại đang có phim. Không thể xóa."; return RedirectToAction(nameof(Index)); }
        _context.Genres.Remove(g); await _context.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
}
