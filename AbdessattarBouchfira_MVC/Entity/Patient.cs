using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("Patient")]
public class Patient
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

    [Required(ErrorMessage = "La date de naissance est obligatoire.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date de naissance")]
    [CustomValidation(typeof(Patient), nameof(ValiderDateNaissance))]
    public DateTime DateNaissance { get; set; }

    [Required(ErrorMessage = "Le CIN est obligatoire.")]
    [StringLength(12, ErrorMessage = "Le CIN ne peut pas dépasser 12 caractères.")]
    [RegularExpression(@"^[A-Za-z]{1,2}\d{4,10}$", ErrorMessage = "Le CIN doit contenir une ou deux lettres suivies de chiffres.")]
    [Display(Name = "CIN")]
    public string? CIN { get; set; }

    [Phone(ErrorMessage = "Le numéro de téléphone n'est pas valide.")]
    [Display(Name = "Téléphone")]
    public string? Telephone { get; set; }

    [EmailAddress(ErrorMessage = "L'adresse courriel n'est pas valide.")]
    [Display(Name = "Adresse courriel")]
    public string? Email { get; set; }

    [StringLength(300, ErrorMessage = "L'adresse ne peut pas dépasser 300 caractères.")]
    [Display(Name = "Adresse")]
    public string? Adresse { get; set; }

    public static ValidationResult? ValiderDateNaissance(DateTime dateNaissance, ValidationContext _) =>
        dateNaissance.Date < DateTime.Today
            ? ValidationResult.Success
            : new ValidationResult("La date de naissance doit être dans le passé.");
    public ICollection<RendezVous> RendezVous { get; set; } = new List<RendezVous>();
    public ICollection<Consultation> Consultations { get; set; } = new List<Consultation>();
    public ICollection<Facture> Factures { get; set; } = new List<Facture>();
}
