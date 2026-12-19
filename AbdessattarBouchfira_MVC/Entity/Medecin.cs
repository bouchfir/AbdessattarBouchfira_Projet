using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("Medecin")]
public class Medecin
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Nom { get; set; } = string.Empty;
    [Required, StringLength(80)] public string Prenom { get; set; } = string.Empty;
    [Phone] public string? Telephone { get; set; }
    public int SpecialiteId { get; set; }
    public Specialite? Specialite { get; set; }
    public string? UserId { get; set; }
    public ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
}
