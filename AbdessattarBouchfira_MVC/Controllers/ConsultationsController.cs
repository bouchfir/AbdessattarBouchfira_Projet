using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AbdessattarBouchfira_MVC.Data;
using AbdessattarBouchfira_MVC.Entity;

namespace AbdessattarBouchfira_MVC.Controllers;

[Authorize]
public class ConsultationsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ConsultationsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Rendez-vous sans consultation et non annulés (+ celui déjà choisi)
    private async Task LoadRendezVousAsync(int? selectedId = null)
    {
        var list = await _context.RendezVous
            .Include(r => r.Patient)
            .Include(r => r.Medecin)
            .Where(r => r.Statut != "Annulé" &&
                        !_context.Consultations.Any(c => c.RendezVousId == r.Id))
            .OrderByDescending(r => r.DateHeure)
            .ToListAsync();

        ViewData["RendezVousId"] = new SelectList(
            list.Select(r => new
            {
                r.Id,
                Texte = $"{r.DateHeure:dd/MM/yyyy HH:mm} - {r.Patient?.Nom} {r.Patient?.Prenom} - Dr {r.Medecin?.Nom}"
            }),
            "Id", "Texte", selectedId);
    }

    private IQueryable<Consultation> WithDetails()
    {
        return _context.Consultations
            .Include(c => c.Patient)
            .Include(c => c.RendezVous)
            .ThenInclude(r => r!.Medecin);
    }

    // GET: Consultations
    [Authorize(Roles = "Admin,Secretaire,Medecin")]
    public async Task<IActionResult> Index()
    {
        return View(await WithDetails().OrderByDescending(c => c.Date).ToListAsync());
    }

    // GET: Consultations/Details/5
    [Authorize(Roles = "Admin,Secretaire,Medecin")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var consultation = await WithDetails().FirstOrDefaultAsync(c => c.Id == id);
        if (consultation == null) return NotFound();

        return View(consultation);
    }

    // GET: Consultations/Create?rendezVousId=3
    [Authorize(Roles = "Admin,Medecin")]
    public async Task<IActionResult> Create(int? rendezVousId)
    {
        await LoadRendezVousAsync(rendezVousId);
        return View(new Consultation { Date = DateTime.Now, RendezVousId = rendezVousId ?? 0 });
    }

    // POST: Consultations/Create
    [Authorize(Roles = "Admin,Medecin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Date,Diagnostic,Notes,RendezVousId")] Consultation consultation)
    {
        var rdv = await _context.RendezVous.FindAsync(consultation.RendezVousId);
        if (rdv == null)
        {
            ModelState.AddModelError(nameof(Consultation.RendezVousId), "Choisissez un rendez-vous.");
        }
        else if (await _context.Consultations.AnyAsync(c => c.RendezVousId == rdv.Id))
        {
            ModelState.AddModelError(nameof(Consultation.RendezVousId), "Ce rendez-vous a déjà une consultation.");
        }

        if (ModelState.IsValid && rdv != null)
        {
            consultation.PatientId = rdv.PatientId; // le patient vient du rendez-vous
            rdv.Statut = "Terminé";
            _context.Add(consultation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await LoadRendezVousAsync(consultation.RendezVousId);
        return View(consultation);
    }

    // GET: Consultations/Edit/5
    [Authorize(Roles = "Admin,Medecin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var consultation = await WithDetails().FirstOrDefaultAsync(c => c.Id == id);
        if (consultation == null) return NotFound();

        return View(consultation);
    }

    // POST: Consultations/Edit/5
    [Authorize(Roles = "Admin,Medecin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Date,Diagnostic,Notes")] Consultation consultation)
    {
        if (id != consultation.Id) return NotFound();

        var existing = await WithDetails().FirstOrDefaultAsync(c => c.Id == id);
        if (existing == null) return NotFound();

        // Nettoie les erreurs de validation des propriétés de navigation qui ne sont pas éditées
        ModelState.Remove(nameof(Consultation.Patient));
        ModelState.Remove(nameof(Consultation.RendezVous));
        ModelState.Remove(nameof(Consultation.PatientId));
        ModelState.Remove(nameof(Consultation.RendezVousId));

        existing.Date = consultation.Date;
        existing.Diagnostic = consultation.Diagnostic;
        existing.Notes = consultation.Notes;

        if (ModelState.IsValid)
        {
            await _context.SaveChangesAsync();
            TempData["Message"] = "La consultation a été enregistrée avec succès.";
            return RedirectToAction(nameof(Index));
        }
        return View(existing);
    }

    // GET: Consultations/Delete/5
    [Authorize(Roles = "Admin,Medecin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var consultation = await WithDetails().FirstOrDefaultAsync(c => c.Id == id);
        if (consultation == null) return NotFound();

        return View(consultation);
    }

    // POST: Consultations/Delete/5
    [Authorize(Roles = "Admin,Medecin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var consultation = await _context.Consultations.FindAsync(id);
        if (consultation != null)
        {
            try
            {
                _context.Consultations.Remove(consultation);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Erreur"] = "Impossible de supprimer cette consultation : des ordonnances ou des factures y sont liées.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
