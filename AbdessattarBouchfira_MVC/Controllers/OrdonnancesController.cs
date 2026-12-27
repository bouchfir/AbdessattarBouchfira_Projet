using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AbdessattarBouchfira_MVC.Data;
using AbdessattarBouchfira_MVC.Entity;
using AbdessattarBouchfira_MVC.ViewModels;

namespace AbdessattarBouchfira_MVC.Controllers;

[Authorize(Roles = "Admin,Medecin")]
public class OrdonnancesController : Controller
{
    private readonly ApplicationDbContext _context;

    public OrdonnancesController(ApplicationDbContext context)
    {
        _context = context;
    }

    private IQueryable<Ordonnance> WithDetails()
    {
        return _context.Ordonnances
            .Include(o => o.Consultation)
            .ThenInclude(c => c!.Patient)
            .Include(o => o.Consultation)
            .ThenInclude(c => c!.RendezVous)
            .ThenInclude(r => r!.Medecin);
    }

    private async Task LoadConsultationsAsync(int? selectedId = null)
    {
        var list = await _context.Consultations
            .Include(c => c.Patient)
            .OrderByDescending(c => c.Date)
            .ToListAsync();

        ViewData["ConsultationId"] = new SelectList(
            list.Select(c => new
            {
                c.Id,
                Texte = $"{c.Date:dd/MM/yyyy HH:mm} - {c.Patient?.Nom} {c.Patient?.Prenom}"
            }),
            "Id", "Texte", selectedId);
    }

    private async Task LoadMedicamentsAsync()
    {
        var list = await _context.Medicaments.OrderBy(m => m.Nom).ToListAsync();
        ViewData["MedicamentId"] = new SelectList(
            list.Select(m => new { m.Id, Texte = $"{m.Nom} {m.Dosage} ({m.Forme})" }),
            "Id", "Texte");
    }

    // GET: Ordonnances
    public async Task<IActionResult> Index()
    {
        return View(await WithDetails().OrderByDescending(o => o.Date).ToListAsync());
    }

    // GET: Ordonnances/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var ordonnance = await WithDetails().FirstOrDefaultAsync(o => o.Id == id);
        if (ordonnance == null) return NotFound();

        var vm = new OrdonnanceDetailsViewModel
        {
            Ordonnance = ordonnance,
            Lignes = await _context.Set<OrdonnanceMedicament>()
                .Include(l => l.Medicament)
                .Where(l => l.OrdonnanceId == id)
                .OrderBy(l => l.Medicament!.Nom)
                .ToListAsync()
        };
        await LoadMedicamentsAsync();
        return View(vm);
    }

    // GET: Ordonnances/Create?consultationId=3
    public async Task<IActionResult> Create(int? consultationId)
    {
        await LoadConsultationsAsync(consultationId);
        return View(new Ordonnance { Date = DateTime.Today, ConsultationId = consultationId ?? 0 });
    }

    // POST: Ordonnances/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Date,ConsultationId")] Ordonnance ordonnance)
    {
        if (!await _context.Consultations.AnyAsync(c => c.Id == ordonnance.ConsultationId))
            ModelState.AddModelError(nameof(Ordonnance.ConsultationId), "Choisissez une consultation.");

        if (ModelState.IsValid)
        {
            _context.Add(ordonnance);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = ordonnance.Id });
        }

        await LoadConsultationsAsync(ordonnance.ConsultationId);
        return View(ordonnance);
    }

    // POST: ajouter un médicament à l'ordonnance
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddLigne(int ordonnanceId, int medicamentId, string? posologie, int dureeJours)
    {
        if (!await _context.Ordonnances.AnyAsync(o => o.Id == ordonnanceId)) return NotFound();

        if (medicamentId == 0 || string.IsNullOrWhiteSpace(posologie) || dureeJours <= 0)
        {
            TempData["Erreur"] = "Choisissez un médicament, une posologie et une durée (> 0).";
        }
        else if (await _context.Set<OrdonnanceMedicament>()
                     .AnyAsync(l => l.OrdonnanceId == ordonnanceId && l.MedicamentId == medicamentId))
        {
            TempData["Erreur"] = "Ce médicament est déjà dans l'ordonnance.";
        }
        else
        {
            _context.Add(new OrdonnanceMedicament
            {
                OrdonnanceId = ordonnanceId,
                MedicamentId = medicamentId,
                Posologie = posologie.Trim(),
                DureeJours = dureeJours
            });
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Details), new { id = ordonnanceId });
    }

    // POST: retirer un médicament
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveLigne(int ordonnanceId, int medicamentId)
    {
        var ligne = await _context.Set<OrdonnanceMedicament>()
            .FirstOrDefaultAsync(l => l.OrdonnanceId == ordonnanceId && l.MedicamentId == medicamentId);
        if (ligne != null)
        {
            _context.Remove(ligne);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Details), new { id = ordonnanceId });
    }

    // GET: Ordonnances/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var ordonnance = await WithDetails().FirstOrDefaultAsync(o => o.Id == id);
        if (ordonnance == null) return NotFound();
        return View(ordonnance);
    }

    // POST: Ordonnances/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Date")] Ordonnance ordonnance)
    {
        if (id != ordonnance.Id) return NotFound();

        var existing = await WithDetails().FirstOrDefaultAsync(o => o.Id == id);
        if (existing == null) return NotFound();

        // Nettoie les erreurs de validation des propriétés de navigation qui ne sont pas éditées
        ModelState.Remove(nameof(Ordonnance.Consultation));
        ModelState.Remove(nameof(Ordonnance.ConsultationId));

        existing.Date = ordonnance.Date;
        if (ModelState.IsValid)
        {
            await _context.SaveChangesAsync();
            TempData["Message"] = "L'ordonnance a été enregistrée avec succès.";
            return RedirectToAction(nameof(Details), new { id });
        }
        return View(existing);
    }

    // GET: Ordonnances/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var ordonnance = await WithDetails().FirstOrDefaultAsync(o => o.Id == id);
        if (ordonnance == null) return NotFound();
        return View(ordonnance);
    }

    // POST: Ordonnances/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ordonnance = await _context.Ordonnances.FindAsync(id);
        if (ordonnance != null)
        {
            try
            {
                var lignes = await _context.Set<OrdonnanceMedicament>()
                    .Where(l => l.OrdonnanceId == id).ToListAsync();
                _context.RemoveRange(lignes);
                _context.Ordonnances.Remove(ordonnance);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Erreur"] = "Impossible de supprimer cette ordonnance.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
