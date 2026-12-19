using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("RendezVous")]
public class RendezVous
{
    public int Id { get; set; }
    [DataType(DataType.DateTime)] public DateTime DateHeure { get; set; }
    [StringLength(20)] public string Statut { get; set; } = "Planifié";
    public string? Motif { get; set; }
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
    public int MedecinId { get; set; }
    public Medecin? Medecin { get; set; }
    public Consultation? Consultation { get; set; }
}
