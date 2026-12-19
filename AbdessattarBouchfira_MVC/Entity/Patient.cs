using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("Patient")]
public class Patient
{
    public int Id { get; set; }
    [Required, StringLength(80)] public string Nom { get; set; } = string.Empty;
    [Required, StringLength(80)] public string Prenom { get; set; } = string.Empty;
    [DataType(DataType.Date)] public DateTime DateNaissance { get; set; }
    [StringLength(20)] public string? CIN { get; set; }
    [Phone] public string? Telephone { get; set; }
    [EmailAddress] public string? Email { get; set; }
    public string? Adresse { get; set; }
    public ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
    public ICollection<Facture> Factures { get; set; } = new List<Facture>();
}
