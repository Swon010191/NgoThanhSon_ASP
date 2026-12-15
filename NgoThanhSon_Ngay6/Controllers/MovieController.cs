using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NgoThanhSon_Ngay6.Models;

[Authorize] // Tất cả action trong controller yêu cầu đăng nhập
public class MovieController : Controller
{
    private readonly NgoThanhSon_Ngay6Context _context;

    public MovieController(NgoThanhSon_Ngay6Context context)
    {
        _context = context;
    }

    // User đã đăng nhập đều có thể xem danh sách
    public async Task<IActionResult> Index()
    {
        var movies = await _context.Movie
            .Include(movie => movie.Genre)
            .ToListAsync();

        return View(movies);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    // Chỉ Admin được thêm phim
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        ViewData["GenreId"] = new SelectList(
            await _context.Genre.OrderBy(g => g.Name).ToListAsync(),
            "Id",
            "Name");

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [Bind("Id,Title,Date,Duration,GenreId")] Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Movie.Add(movie);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewData["GenreId"] = new SelectList(
            await _context.Genre.OrderBy(g => g.Name).ToListAsync(),
            "Id",
            "Name",
            movie.GenreId);

        return View(movie);
    }

    // Chỉ Admin được sửa phim
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie.FindAsync(id);

        if (movie == null)
        {
            return NotFound();
        }

        ViewData["GenreId"] = new SelectList(
            await _context.Genre.OrderBy(g => g.Name).ToListAsync(),
            "Id",
            "Name",
            movie.GenreId);

        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Title,Date,Duration,GenreId")] Movie movie)
    {
        if (id != movie.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(movie);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(movie.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        ViewData["GenreId"] = new SelectList(
            await _context.Genre.OrderBy(g => g.Name).ToListAsync(),
            "Id",
            "Name",
            movie.GenreId);

        return View(movie);
    }

    // Chỉ Admin được xóa phim
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movie = await _context.Movie
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var movie = await _context.Movie.FindAsync(id);

        if (movie != null)
        {
            _context.Movie.Remove(movie);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private bool MovieExists(int? id)
    {
        return _context.Movie.Any(e => e.Id == id);
    }
}
