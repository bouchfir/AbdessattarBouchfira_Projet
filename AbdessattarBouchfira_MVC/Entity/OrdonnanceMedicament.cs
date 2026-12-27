using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("OrdonnanceMedicament")]
// Table de jonction N-N entre Ordonnance et Medicament
public class OrdonnanceMedicament
{
    [Range(1, int.MaxValue, ErrorMessage = "Choisissez une ordonnance.")]
    [Display(Name = "Ordonnance")]
    public int OrdonnanceId { get; set; }
    public Ordonnance? Ordonnance { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choisissez un médicament.")]
    [Display(Name = "Médicament")]
    public int MedicamentId { get; set; }
    public Medicament? Medicament { get; set; }

    [Required(ErrorMessage = "La posologie est obligatoire.")]
    [StringLength(500, ErrorMessage = "La posologie ne peut pas dépasser 500 caractères.")]
    [Display(Name = "Posologie")]
    public string? Posologie { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La durée doit être d'au moins un jour.")]
    [Display(Name = "Durée (jours)")]
    public int DureeJours { get; set; }
}
