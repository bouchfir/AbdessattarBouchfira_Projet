using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("Consultation")]
public class Consultation
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La date de consultation est obligatoire.")]
    [Display(Name = "Date de consultation")]
    public DateTime Date { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Le diagnostic est obligatoire.")]
    [StringLength(2000, ErrorMessage = "Le diagnostic ne peut pas dépasser 2 000 caractères.")]
    [Display(Name = "Diagnostic")]
    public string? Diagnostic { get; set; }

    [StringLength(4000, ErrorMessage = "Les notes ne peuvent pas dépasser 4 000 caractères.")]
    [Display(Name = "Notes")]
    public string? Notes { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choisissez un rendez-vous.")]
    [Display(Name = "Rendez-vous")]
    public int RendezVousId { get; set; }
    public RendezVous? RendezVous { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Choisissez un patient.")]
    [Display(Name = "Patient")]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }
    public ICollection<Ordonnance> Ordonnances { get; set; } = new List<Ordonnance>();
    public ICollection<Facture> Factures { get; set; } = new List<Facture>();
}
