using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("Specialite")]
public class Specialite
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom de la spécialité est obligatoire.")]
    [StringLength(100, ErrorMessage = "Le nom de la spécialité ne peut pas dépasser 100 caractères.")]
    [Display(Name = "Spécialité")]
    public string Libelle { get; set; } = string.Empty;
    public ICollection<Medecin> Medecins { get; set; } = new List<Medecin>();
}
