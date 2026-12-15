
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Temp1.Models;

public class ConcacController : Controller
{
    private readonly Temp1Context _context;

    public ConcacController(Temp1Context context)
    {
        _context = context;
    }

    // GET: CONCACS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Concac.ToListAsync());
    }

    // GET: CONCACS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var concac = await _context.Concac
            .FirstOrDefaultAsync(m => m.ID == id);
        if (concac == null)
        {
            return NotFound();
        }

        return View(concac);
    }

    // GET: CONCACS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CONCACS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ID,Name,Age,Price")] Concac concac)
    {
        if (ModelState.IsValid)
        {
            _context.Add(concac);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(concac);
    }

    // GET: CONCACS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var concac = await _context.Concac.FindAsync(id);
        if (concac == null)
        {
            return NotFound();
        }
        return View(concac);
    }

    // POST: CONCACS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("ID,Name,Age,Price")] Concac concac)
    {
        if (id != concac.ID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(concac);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ConcacExists(concac.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(concac);
    }

    // GET: CONCACS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var concac = await _context.Concac
            .FirstOrDefaultAsync(m => m.ID == id);
        if (concac == null)
        {
            return NotFound();
        }

        return View(concac);
    }

    // POST: CONCACS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var concac = await _context.Concac.FindAsync(id);
        if (concac != null)
        {
            _context.Concac.Remove(concac);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ConcacExists(int? id)
    {
        return _context.Concac.Any(e => e.ID == id);
    }
}
