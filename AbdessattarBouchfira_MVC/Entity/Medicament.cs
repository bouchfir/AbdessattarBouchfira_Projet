using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("Medicament")]
public class Medicament
{
    public int Id { get; set; }
    [Required, StringLength(120)] public string Nom { get; set; } = string.Empty;
    [StringLength(50)] public string? Dosage { get; set; }
    [StringLength(50)] public string? Forme { get; set; }
    public ICollection<OrdonnanceMedicament> Ordonnances { get; set; } = new List<OrdonnanceMedicament>();
}
