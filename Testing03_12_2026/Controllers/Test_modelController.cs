
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Testing03_12_2026.Models;

public class Test_modelController : Controller
{
    private readonly Testing03_12_2026Context _context;

    public Test_modelController(Testing03_12_2026Context context)
    {
        _context = context;
    }

    // GET: TEST_MODELS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Test_model.ToListAsync());
    }

    // GET: TEST_MODELS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var test_model = await _context.Test_model
            .FirstOrDefaultAsync(m => m.ID == id);
        if (test_model == null)
        {
            return NotFound();
        }

        return View(test_model);
    }

    // GET: TEST_MODELS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TEST_MODELS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ID,Name,Age,Price")] Test_model test_model)
    {
        if (ModelState.IsValid)
        {
            _context.Add(test_model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(test_model);
    }

    // GET: TEST_MODELS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var test_model = await _context.Test_model.FindAsync(id);
        if (test_model == null)
        {
            return NotFound();
        }
        return View(test_model);
    }

    // POST: TEST_MODELS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("ID,Name,Age,Price")] Test_model test_model)
    {
        if (id != test_model.ID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(test_model);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Test_modelExists(test_model.ID))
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
        return View(test_model);
    }

    // GET: TEST_MODELS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var test_model = await _context.Test_model
            .FirstOrDefaultAsync(m => m.ID == id);
        if (test_model == null)
        {
            return NotFound();
        }

        return View(test_model);
    }

    // POST: TEST_MODELS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var test_model = await _context.Test_model.FindAsync(id);
        if (test_model != null)
        {
            _context.Test_model.Remove(test_model);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool Test_modelExists(int? id)
    {
        return _context.Test_model.Any(e => e.ID == id);
    }
}
