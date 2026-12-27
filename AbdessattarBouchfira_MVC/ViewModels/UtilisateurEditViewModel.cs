using System.ComponentModel.DataAnnotations;

namespace AbdessattarBouchfira_MVC.ViewModels;

public class UtilisateurEditViewModel
{
    [Required]
    public string Id { get; set; } = string.Empty;

    [Display(Name = "Adresse courriel")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choisissez un rôle.")]
    [Display(Name = "Rôle")]
    public string Role { get; set; } = string.Empty;

    [Display(Name = "Fiche médecin")]
    public int? MedecinId { get; set; }
}
