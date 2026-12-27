namespace AbdessattarBouchfira_MVC.ViewModels;

public class UtilisateurListItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = "(aucun rôle)";
    public string? MedecinNom { get; set; }
}
