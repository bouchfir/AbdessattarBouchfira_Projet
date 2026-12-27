using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AbdessattarBouchfira_MVC.Entity;
using AbdessattarBouchfira_MVC.Data;

namespace AbdessattarBouchfira_MVC.Controllers;

[Authorize(Roles = "Admin")]
public class MedecinsController : Controller
{
    private readonly ApplicationDbContext _context;

    public MedecinsController(ApplicationDbContext context)
    {
        _context = context;
    }

    private void LoadSpecialites(int? selected = null)
    {
        ViewData["SpecialiteId"] = new SelectList(_context.Specialites, "Id", "Libelle", selected);
    }

    // GET: Medecins
    public async Task<IActionResult> Index()
    {
        return View(await _context.Medecins.Include(m => m.Specialite).ToListAsync());
    }

    // GET: Medecins/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var medecin = await _context.Medecins
            .Include(m => m.Specialite)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (medecin == null) return NotFound();

        return View(medecin);
    }

    // GET: Medecins/Create
    public IActionResult Create()
    {
        LoadSpecialites();
        return View();
    }

    // POST: Medecins/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nom,Prenom,Telephone,SpecialiteId")] Medecin medecin)
    {
        if (ModelState.IsValid)
        {
            _context.Add(medecin);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        LoadSpecialites(medecin.SpecialiteId);
        return View(medecin);
    }

    // GET: Medecins/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var medecin = await _context.Medecins.FindAsync(id);
        if (medecin == null) return NotFound();

        LoadSpecialites(medecin.SpecialiteId);
        return View(medecin);
    }

    // POST: Medecins/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Prenom,Telephone,SpecialiteId")] Medecin medecin)
    {
        if (id != medecin.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                // On ne modifie que les champs du formulaire (UserId reste intact)
                var existing = await _context.Medecins.FindAsync(id);
                if (existing == null) return NotFound();

                existing.Nom = medecin.Nom;
                existing.Prenom = medecin.Prenom;
                existing.Telephone = medecin.Telephone;
                existing.SpecialiteId = medecin.SpecialiteId;
                await _context.SaveChangesAsync();
                TempData["Message"] = "Le médecin a été enregistré avec succès.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MedecinExists(medecin.Id)) return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        LoadSpecialites(medecin.SpecialiteId);
        return View(medecin);
    }

    // GET: Medecins/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var medecin = await _context.Medecins
            .Include(m => m.Specialite)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (medecin == null) return NotFound();

        return View(medecin);
    }

    // POST: Medecins/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var medecin = await _context.Medecins.FindAsync(id);
        if (medecin != null)
        {
            _context.Medecins.Remove(medecin);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool MedecinExists(int id)
    {
        return _context.Medecins.Any(e => e.Id == id);
    }
}