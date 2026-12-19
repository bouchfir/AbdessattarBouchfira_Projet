using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("Specialite")]
public class Specialite
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Libelle { get; set; } = string.Empty;
    public ICollection<Medecin> Medecins { get; set; } = new List<Medecin>();
}
