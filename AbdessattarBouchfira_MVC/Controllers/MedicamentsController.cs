using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AbdessattarBouchfira_MVC.Data;
using AbdessattarBouchfira_MVC.Entity;

namespace AbdessattarBouchfira_MVC.Controllers;

public class MedicamentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public MedicamentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Medicaments
    public async Task<IActionResult> Index()
    {
        return View(await _context.Medicaments.OrderBy(m => m.Nom).ToListAsync());
    }

    // GET: Medicaments/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var medicament = await _context.Medicaments.FirstOrDefaultAsync(m => m.Id == id);
        if (medicament == null) return NotFound();

        return View(medicament);
    }

    // GET: Medicaments/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Medicaments/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nom,Dosage,Forme")] Medicament medicament)
    {
        if (ModelState.IsValid)
        {
            _context.Add(medicament);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(medicament);
    }

    // GET: Medicaments/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var medicament = await _context.Medicaments.FindAsync(id);
        if (medicament == null) return NotFound();

        return View(medicament);
    }

    // POST: Medicaments/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Dosage,Forme")] Medicament medicament)
    {
        if (id != medicament.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var existing = await _context.Medicaments.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Nom = medicament.Nom;
            existing.Dosage = medicament.Dosage;
            existing.Forme = medicament.Forme;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(medicament);
    }

    // GET: Medicaments/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var medicament = await _context.Medicaments.FirstOrDefaultAsync(m => m.Id == id);
        if (medicament == null) return NotFound();

        return View(medicament);
    }

    // POST: Medicaments/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var medicament = await _context.Medicaments.FindAsync(id);
        if (medicament != null)
        {
            try
            {
                _context.Medicaments.Remove(medicament);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Erreur"] = "Impossible de supprimer ce médicament : il est utilisé dans des ordonnances.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
