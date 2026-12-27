using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AbdessattarBouchfira_MVC.Data;
using AbdessattarBouchfira_MVC.Entity;

namespace AbdessattarBouchfira_MVC.Controllers;

[Authorize(Roles = "Admin")]
public class SpecialitesController : Controller
{
    private readonly ApplicationDbContext _context;

    public SpecialitesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Specialites
    public async Task<IActionResult> Index()
    {
        return View(await _context.Specialites.OrderBy(s => s.Libelle).ToListAsync());
    }

    // GET: Specialites/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var specialite = await _context.Specialites.FirstOrDefaultAsync(s => s.Id == id);
        if (specialite == null) return NotFound();

        return View(specialite);
    }

    // GET: Specialites/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Specialites/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Libelle")] Specialite specialite)
    {
        if (ModelState.IsValid)
        {
            _context.Add(specialite);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(specialite);
    }

    // GET: Specialites/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var specialite = await _context.Specialites.FindAsync(id);
        if (specialite == null) return NotFound();

        return View(specialite);
    }

    // POST: Specialites/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Libelle")] Specialite specialite)
    {
        if (id != specialite.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var existing = await _context.Specialites.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Libelle = specialite.Libelle;

            await _context.SaveChangesAsync();
            TempData["Message"] = "La spécialité a été enregistrée avec succès.";
            return RedirectToAction(nameof(Index));
        }
        return View(specialite);
    }

    // GET: Specialites/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var specialite = await _context.Specialites.FirstOrDefaultAsync(s => s.Id == id);
        if (specialite == null) return NotFound();

        return View(specialite);
    }

    // POST: Specialites/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var specialite = await _context.Specialites.FindAsync(id);
        if (specialite != null)
        {
            try
            {
                _context.Specialites.Remove(specialite);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Erreur"] = "Impossible de supprimer cette spécialité : des médecins y sont rattachés.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
