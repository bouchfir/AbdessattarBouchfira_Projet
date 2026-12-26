using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AbdessattarBouchfira_MVC.Data;
using AbdessattarBouchfira_MVC.Entity;

namespace AbdessattarBouchfira_MVC.Controllers;

[Authorize]
public class PatientsController : Controller
{
    private readonly ApplicationDbContext _context;

    public PatientsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Patients
    [Authorize(Roles = "Admin,Secretaire,Medecin")]
    public async Task<IActionResult> Index()
    {
        return View(await _context.Patients
            .OrderBy(p => p.Nom)
            .ThenBy(p => p.Prenom)
            .ToListAsync());
    }

    // GET: Patients/Details/5
    [Authorize(Roles = "Admin,Secretaire,Medecin")]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);
        if (patient == null) return NotFound();

        return View(patient);
    }

    // GET: Patients/Create
    [Authorize(Roles = "Admin,Secretaire")]
    public IActionResult Create()
    {
        return View();
    }

    // POST: Patients/Create
    [Authorize(Roles = "Admin,Secretaire")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nom,Prenom,DateNaissance,CIN,Telephone,Email,Adresse")] Patient patient)
    {
        if (ModelState.IsValid)
        {
            _context.Add(patient);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(patient);
    }

    // GET: Patients/Edit/5
    [Authorize(Roles = "Admin,Secretaire")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var patient = await _context.Patients.FindAsync(id);
        if (patient == null) return NotFound();

        return View(patient);
    }

    // POST: Patients/Edit/5
    [Authorize(Roles = "Admin,Secretaire")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Prenom,DateNaissance,CIN,Telephone,Email,Adresse")] Patient patient)
    {
        if (id != patient.Id) return NotFound();

        if (ModelState.IsValid)
        {
            var existing = await _context.Patients.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Nom = patient.Nom;
            existing.Prenom = patient.Prenom;
            existing.DateNaissance = patient.DateNaissance;
            existing.CIN = patient.CIN;
            existing.Telephone = patient.Telephone;
            existing.Email = patient.Email;
            existing.Adresse = patient.Adresse;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(patient);
    }

    // GET: Patients/Delete/5
    [Authorize(Roles = "Admin,Secretaire")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var patient = await _context.Patients.FirstOrDefaultAsync(p => p.Id == id);
        if (patient == null) return NotFound();

        return View(patient);
    }

    // POST: Patients/Delete/5
    [Authorize(Roles = "Admin,Secretaire")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var patient = await _context.Patients.FindAsync(id);
        if (patient != null)
        {
            try
            {
                _context.Patients.Remove(patient);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                TempData["Erreur"] = "Impossible de supprimer ce patient : il a des rendez-vous, consultations ou factures.";
            }
        }
        return RedirectToAction(nameof(Index));
    }
}
