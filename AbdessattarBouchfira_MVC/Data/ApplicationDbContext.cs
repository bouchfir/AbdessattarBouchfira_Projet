using AbdessattarBouchfira_MVC.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AbdessattarBouchfira_MVC.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Medecin> Medecins => Set<Medecin>();
    public DbSet<Specialite> Specialites => Set<Specialite>();
    public DbSet<RendezVous> RendezVous => Set<RendezVous>();
    public DbSet<Consultation> Consultations => Set<Consultation>();
    public DbSet<Ordonnance> Ordonnances => Set<Ordonnance>();
    public DbSet<Medicament> Medicaments => Set<Medicament>();
    public DbSet<OrdonnanceMedicament> OrdonnanceMedicaments => Set<OrdonnanceMedicament>();
    public DbSet<Facture> Factures => Set<Facture>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<OrdonnanceMedicament>().HasKey(x => new { x.OrdonnanceId, x.MedicamentId });

        modelBuilder.Entity<RendezVous>()
            .HasOne(r => r.Consultation).WithOne(c => c.RendezVous)
            .HasForeignKey<Consultation>(c => c.RendezVousId);

        // Évite les erreurs SQL Server de "multiple cascade paths"
        foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;
    }
}