using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("RendezVous")]
public class RendezVous
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La date et l'heure sont obligatoires.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Date et heure")]
    public DateTime DateHeure { get; set; }

    [Required(ErrorMessage = "Le statut est obligatoire.")]
    [StringLength(20, ErrorMessage = "Le statut ne peut pas dépasser 20 caractères.")]
    [Display(Name = "Statut")]
    public string Statut { get; set; } = "Planifié";

    [StringLength(300, ErrorMessage = "Le motif ne peut pas dépasser 300 caractères.")]
    [Display(Name = "Motif")]
    public string? Motif { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choisissez un patient.")]
    [Display(Name = "Patient")]
    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choisissez un médecin.")]
    [Display(Name = "Médecin")]
    public int MedecinId { get; set; }
    public Medecin? Medecin { get; set; }
    public Consultation? Consultation { get; set; }
}
