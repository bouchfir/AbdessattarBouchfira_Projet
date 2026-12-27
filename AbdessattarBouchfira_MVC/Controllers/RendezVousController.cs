using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AbdessattarBouchfira_MVC.Data;
using AbdessattarBouchfira_MVC.Entity;

namespace AbdessattarBouchfira_MVC.Controllers;

[Authorize]
public class RendezVousController : Controller
{
    private static readonly string[] Statuts = { "Planifié", "Terminé", "Annulé" };
    private readonly ApplicationDbContext _context;

    public RendezVousController(ApplicationDbContext context)
    {
        _context = context;
    }

    private void LoadLists(RendezVous? rdv = null)
    {
        ViewData["PatientId"] = new SelectList(
            _context.Patients.OrderBy(p => p.Nom).Select(p => new { p.Id, Nom = p.Nom + " " + p.Prenom }),
            "Id", "Nom", rdv?.PatientId);
        ViewData["MedecinId"] = new SelectList(
            _context.Medecins.OrderBy(m => m.Nom).Select(m => new { m.Id, Nom = "Dr " + m.Nom + " " + m.Prenom }),
            "Id", "Nom", rdv?.MedecinId);
        ViewData["Statut"] = new SelectList(Statuts, rdv?.Statut);
    }

    // Règle métier : un médecin ne peut pas avoir deux rendez-vous à la même date et heure
    private async Task CheckConflictAsync(RendezVous rdv)
    {
        var conflict = await _context.RendezVous.AnyAsync(r =>
            r.MedecinId == rdv.MedecinId &&
            r.DateHeure == rdv.DateHeure &&
            r.Statut != "Annulé" &&
            r.Id != rdv.Id);
        if (conflict)
            ModelState.AddModelError(nameof(RendezVous.DateHeure),
                "Ce médecin a déjà un rendez-vous à cette date et heure.");
    }

    [Authorize(Roles = "Admin,Secretaire,Medecin")]
    public async Task<IActionResult> Index(string? statut)
    {
        if (!Statuts.Contains(statut))
            statut = null;

        IQueryable<RendezVous> list = _context.RendezVous
            .Include(r => r.Patient)
            .Include(r => r.Medecin);
        if (statut != null)
            list = list.Where(r => r.Statut == statut);

        ViewBag.StatutSelectionne = statut;
        ViewBag.Statuts = Statuts;
        return View(await list.OrderBy(r => r.DateHeure).ToListAsync());
    }

    [Authorize(Roles = "Admin,Secretaire,Medecin")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var rdv = await _context.RendezVous
            .Include(r => r.Patient)
            .Include(r => r.Medecin)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (rdv == null) return NotFound();
        return View(rdv);
    }

    [Authorize(Roles = "Admin,Secretaire")]
    public IActionResult Create()
    {
        var rdv = new RendezVous { DateHeure = DateTime.Today.AddDays(1).AddHours(9), Statut = "Planifié" };
        LoadLists(rdv);
        return View(rdv);
    }

    [Authorize(Roles = "Admin,Secretaire")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("DateHeure,Statut,Motif,PatientId,MedecinId")] RendezVous rdv)
    {
        if (rdv.DateHeure < DateTime.Now)
            ModelState.AddModelError(nameof(RendezVous.DateHeure), "Un rendez-vous ne peut pas être fixé dans le passé.");

        await CheckConflictAsync(rdv);
        if (ModelState.IsValid)
        {
            _context.Add(rdv);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        LoadLists(rdv);
        return View(rdv);
    }

    [Authorize(Roles = "Admin,Secretaire")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var rdv = await _context.RendezVous.FindAsync(id);
        if (rdv == null) return NotFound();
        LoadLists(rdv);
        return View(rdv);
    }

    [Authorize(Roles = "Admin,Secretaire")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,DateHeure,Statut,Motif,PatientId,MedecinId")] RendezVous rdv)
    {
        if (id != rdv.Id) return NotFound();

        await CheckConflictAsync(rdv);
        if (ModelState.IsValid)
        {
            var existing = await _context.RendezVous.FindAsync(id);
            if (existing == null) return NotFound();

            existing.DateHeure = rdv.DateHeure;
            existing.Statut = rdv.Statut;
            existing.Motif = rdv.Motif;
            existing.PatientId = rdv.PatientId;
            existing.MedecinId = rdv.MedecinId;
            await _context.SaveChangesAsync();
            TempData["Message"] = "Le rendez-vous a été enregistré avec succès.";
            return RedirectToAction(nameof(Index));
        }
        LoadLists(rdv);
        return View(rdv);
    }

    [Authorize(Roles = "Admin,Secretaire")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var rdv = await _context.RendezVous
            .Include(r => r.Patient)
            .Include(r => r.Medecin)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (rdv == null) return NotFound();
        return View(rdv);
    }

    [Authorize(Roles = "Admin,Secretaire")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var rdv = await _context.RendezVous.FindAsync(id);
        if (rdv != null)
        {
            try
            {
                _context.RendezVous.Remove(rdv);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Erreur"] = "Impossible de supprimer ce rendez-vous : une consultation y est liée.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}