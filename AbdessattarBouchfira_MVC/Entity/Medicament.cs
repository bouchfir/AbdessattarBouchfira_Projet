using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("Medicament")]
public class Medicament
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du médicament est obligatoire.")]
    [StringLength(120, ErrorMessage = "Le nom ne peut pas dépasser 120 caractères.")]
    [Display(Name = "Médicament")]
    public string Nom { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Le dosage ne peut pas dépasser 50 caractères.")]
    [Display(Name = "Dosage")]
    public string? Dosage { get; set; }

    [StringLength(50, ErrorMessage = "La forme ne peut pas dépasser 50 caractères.")]
    [Display(Name = "Forme")]
    public string? Forme { get; set; }
    public ICollection<OrdonnanceMedicament> Ordonnances { get; set; } = new List<OrdonnanceMedicament>();
}
