using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("Medecin")]
public class Medecin
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(80, ErrorMessage = "Le nom ne peut pas dépasser 80 caractères.")]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(80, ErrorMessage = "Le prénom ne peut pas dépasser 80 caractères.")]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Le numéro de téléphone n'est pas valide.")]
    [Display(Name = "Téléphone")]
    public string? Telephone { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choisissez une spécialité.")]
    [Display(Name = "Spécialité")]
    public int SpecialiteId { get; set; }
    public Specialite? Specialite { get; set; }

    [Display(Name = "Compte utilisateur")]
    public string? UserId { get; set; }
    public ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
}
