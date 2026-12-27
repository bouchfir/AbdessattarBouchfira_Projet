using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AbdessattarBouchfira_MVC.Data;
using AbdessattarBouchfira_MVC.Entity;
using AbdessattarBouchfira_MVC.Services;

namespace AbdessattarBouchfira_MVC.Controllers;

[Authorize(Roles = "Admin,Secretaire")]
public class FacturesController : Controller
{
    private static readonly string[] ModesPaiement = { "Espèces", "Carte", "Virement" };
    private static readonly string[] Statuts = { "Payée", "Non payée" };

    private readonly ApplicationDbContext _context;
    private readonly IFactureService _factureService;

    public FacturesController(ApplicationDbContext context, IFactureService factureService)
    {
        _context = context;
        _factureService = factureService;
    }

    private async Task LoadConsultationsAsync(int? selectedId = null)
    {
        var consultations = await _context.Consultations
            .Include(c => c.Patient)
            .Include(c => c.RendezVous)
            .ThenInclude(r => r!.Medecin)
            .OrderByDescending(c => c.Date)
            .ToListAsync();

        ViewData["ConsultationId"] = new SelectList(
            consultations.Select(c => new
            {
                c.Id,
                Texte = $"{c.Date:dd/MM/yyyy HH:mm} - {c.Patient?.Nom} {c.Patient?.Prenom} - Dr {c.RendezVous?.Medecin?.Nom}"
            }),
            "Id", "Texte", selectedId);
    }

    private void LoadChoices(string? modePaiement = null, string? statut = null)
    {
        ViewData["ModePaiement"] = new SelectList(ModesPaiement, modePaiement);
        ViewData["Statut"] = new SelectList(Statuts, statut);
    }

    private IQueryable<Facture> WithDetails()
    {
        return _context.Factures
            .Include(f => f.Patient)
            .Include(f => f.Consultation)
            .ThenInclude(c => c!.RendezVous)
            .ThenInclude(r => r!.Medecin);
    }

    // GET: Factures
    public async Task<IActionResult> Index(string? statut)
    {
        if (!Statuts.Contains(statut))
            statut = null;

        ViewBag.TotalPaye = await _factureService.ObtenirTotalPayeAsync();
        ViewBag.TotalImpaye = await _factureService.ObtenirTotalImpayeeAsync();
        ViewBag.StatutSelectionne = statut;

        var factures = WithDetails();
        if (statut != null)
            factures = factures.Where(f => f.Statut == statut);

        return View(await factures.OrderByDescending(f => f.Date).ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarquerPayee(int id)
    {
        if (!await _factureService.MarquerCommePayeeAsync(id))
            return NotFound();

        TempData["Message"] = "La facture a été marquée comme payée.";
        return RedirectToAction(nameof(Index));
    }

    // GET: Factures/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var facture = await WithDetails().FirstOrDefaultAsync(f => f.Id == id);
        if (facture == null) return NotFound();

        return View(facture);
    }

    // GET: Factures/Create
    public async Task<IActionResult> Create()
    {
        await LoadConsultationsAsync();
        LoadChoices();
        return View(new Facture { Date = DateTime.Now });
    }

    // POST: Factures/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Date,Montant,ModePaiement,Statut,ConsultationId")] Facture facture)
    {
        var consultation = await _context.Consultations.FindAsync(facture.ConsultationId);
        if (consultation == null)
        {
            ModelState.AddModelError(nameof(Facture.ConsultationId), "Choisissez une consultation.");
        }

        if (!ModesPaiement.Contains(facture.ModePaiement))
        {
            ModelState.AddModelError(nameof(Facture.ModePaiement), "Choisissez un mode de paiement valide.");
        }

        if (!Statuts.Contains(facture.Statut))
        {
            ModelState.AddModelError(nameof(Facture.Statut), "Choisissez un statut valide.");
        }

        if (ModelState.IsValid && consultation != null)
        {
            facture.PatientId = consultation.PatientId;
            _context.Add(facture);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        await LoadConsultationsAsync(facture.ConsultationId);
        LoadChoices(facture.ModePaiement, facture.Statut);
        return View(facture);
    }

    // GET: Factures/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var facture = await WithDetails().FirstOrDefaultAsync(f => f.Id == id);
        if (facture == null) return NotFound();

        LoadChoices(facture.ModePaiement, facture.Statut);
        return View(facture);
    }

    // POST: Factures/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Date,Montant,ModePaiement,Statut")] Facture facture)
    {
        if (id != facture.Id) return NotFound();

        var existing = await WithDetails().FirstOrDefaultAsync(f => f.Id == id);
        if (existing == null) return NotFound();

        // Nettoie les erreurs de validation des propriétés de navigation qui ne sont pas éditées
        ModelState.Remove(nameof(Facture.Patient));
        ModelState.Remove(nameof(Facture.Consultation));
        ModelState.Remove(nameof(Facture.PatientId));
        ModelState.Remove(nameof(Facture.ConsultationId));

        if (!ModesPaiement.Contains(facture.ModePaiement))
        {
            ModelState.AddModelError(nameof(Facture.ModePaiement), "Choisissez un mode de paiement valide.");
        }

        if (!Statuts.Contains(facture.Statut))
        {
            ModelState.AddModelError(nameof(Facture.Statut), "Choisissez un statut valide.");
        }

        if (ModelState.IsValid)
        {
            existing.Date = facture.Date;
            existing.Montant = facture.Montant;
            existing.ModePaiement = facture.ModePaiement;
            existing.Statut = facture.Statut;

            await _context.SaveChangesAsync();
            TempData["Message"] = "La facture a été enregistrée avec succès.";
            return RedirectToAction(nameof(Index));
        }

        existing.Date = facture.Date;
        existing.Montant = facture.Montant;
        existing.ModePaiement = facture.ModePaiement;
        existing.Statut = facture.Statut;
        LoadChoices(facture.ModePaiement, facture.Statut);
        return View(existing);
    }

    // GET: Factures/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var facture = await WithDetails().FirstOrDefaultAsync(f => f.Id == id);
        if (facture == null) return NotFound();

        return View(facture);
    }

    // POST: Factures/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var facture = await _context.Factures.FindAsync(id);
        if (facture != null)
        {
            try
            {
                _context.Factures.Remove(facture);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Erreur"] = "Impossible de supprimer cette facture en raison d'une contrainte de base de données.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
