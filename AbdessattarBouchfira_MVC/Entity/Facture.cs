using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("Facture")]
public class Facture
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    [Column(TypeName = "decimal(10,2)")] public decimal Montant { get; set; }
    [StringLength(30)] public string ModePaiement { get; set; } = "Espèces";
    [StringLength(20)] public string Statut { get; set; } = "Non payée";
    public int ConsultationId { get; set; }
    public Consultation? Consultation { get; set; }
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
}
