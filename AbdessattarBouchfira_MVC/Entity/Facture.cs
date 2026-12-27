using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("Facture")]
public class Facture
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La date de facture est obligatoire.")]
    [Display(Name = "Date de facture")]
    public DateTime Date { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(10,2)")]
    [Range(typeof(decimal), "0.01", "99999999.99", ErrorMessage = "Le montant doit être supérieur à zéro.")]
    [Display(Name = "Montant (DH)")]
    public decimal Montant { get; set; }

    [Required(ErrorMessage = "Le mode de paiement est obligatoire.")]
    [StringLength(30, ErrorMessage = "Le mode de paiement ne peut pas dépasser 30 caractères.")]
    [Display(Name = "Mode de paiement")]
    public string ModePaiement { get; set; } = "Espèces";

    [Required(ErrorMessage = "Le statut est obligatoire.")]
    [StringLength(20, ErrorMessage = "Le statut ne peut pas dépasser 20 caractères.")]
    [Display(Name = "Statut")]
    public string Statut { get; set; } = "Non payée";

    [Range(1, int.MaxValue, ErrorMessage = "Choisissez une consultation.")]
    [Display(Name = "Consultation")]
    public int ConsultationId { get; set; }
    public Consultation? Consultation { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Choisissez un patient.")]
    [Display(Name = "Patient")]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
}
