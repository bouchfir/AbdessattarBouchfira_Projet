using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("OrdonnanceMedicament")]
// Table de jonction N-N entre Ordonnance et Medicament
public class OrdonnanceMedicament
{
    public int OrdonnanceId { get; set; }
    public Ordonnance? Ordonnance { get; set; }
    public int MedicamentId { get; set; }
    public Medicament? Medicament { get; set; }
    public string? Posologie { get; set; }
    public int DureeJours { get; set; }
}
