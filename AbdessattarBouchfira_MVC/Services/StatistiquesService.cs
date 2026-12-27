using AbdessattarBouchfira_MVC.Data;
using Microsoft.EntityFrameworkCore;

namespace AbdessattarBouchfira_MVC.Services;

public class StatistiquesService : IStatistiquesService
{
    private readonly ApplicationDbContext _context;

    public StatistiquesService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<StatistiquesCabinet> ObtenirStatistiquesAsync()
    {
        var maintenant = DateTime.Now;
        var debutJour = maintenant.Date;
        var debutMois = new DateTime(maintenant.Year, maintenant.Month, 1);
        var debutMoisSuivant = debutMois.AddMonths(1);

        return new StatistiquesCabinet
        {
            NombrePatients = await _context.Patients.CountAsync(),
            NombreMedecins = await _context.Medecins.CountAsync(),
            RendezVousDuJour = await _context.RendezVous.CountAsync(r =>
                r.DateHeure >= debutJour && r.DateHeure < debutJour.AddDays(1)),
            ConsultationsDuMois = await _context.Consultations.CountAsync(c =>
                c.Date >= debutMois && c.Date < debutMoisSuivant),
            FacturesImpayeesNombre = await _context.Factures.CountAsync(f => f.Statut == "Non payée"),
            FacturesImpayeesTotal = await _context.Factures
                .Where(f => f.Statut == "Non payée")
                .SumAsync(f => (decimal?)f.Montant) ?? 0m,
            RevenusDuMois = await _context.Factures
                .Where(f => f.Statut == "Payée" && f.Date >= debutMois && f.Date < debutMoisSuivant)
                .SumAsync(f => (decimal?)f.Montant) ?? 0m,
            ProchainsRendezVous = await _context.RendezVous
                .Include(r => r.Patient)
                .Include(r => r.Medecin)
                .Where(r => r.Statut == "Planifié" && r.DateHeure >= maintenant)
                .OrderBy(r => r.DateHeure)
                .Take(5)
                .ToListAsync()
        };
    }
}
