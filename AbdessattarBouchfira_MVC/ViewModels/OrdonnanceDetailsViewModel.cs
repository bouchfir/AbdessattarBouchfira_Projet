using AbdessattarBouchfira_MVC.Entity;

namespace AbdessattarBouchfira_MVC.ViewModels;

public class OrdonnanceDetailsViewModel
{
    public Ordonnance Ordonnance { get; set; } = null!;
    public List<OrdonnanceMedicament> Lignes { get; set; } = new();
}
