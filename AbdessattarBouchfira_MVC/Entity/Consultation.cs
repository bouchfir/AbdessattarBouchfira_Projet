using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("Consultation")]
public class Consultation
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string? Diagnostic { get; set; }
    public string? Notes { get; set; }
    public int RendezVousId { get; set; }
    public RendezVous? RendezVous { get; set; }
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
    public ICollection<Ordonnance> Ordonnances { get; set; } = new List<Ordonnance>();
    public ICollection<Facture> Factures { get; set; } = new List<Facture>();
}
