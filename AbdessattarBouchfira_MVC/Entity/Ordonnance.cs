using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("Ordonnance")]
public class Ordonnance
{
    public int Id { get; set; }

    [Required(ErrorMessage = "La date de l'ordonnance est obligatoire.")]
    [Display(Name = "Date de l'ordonnance")]
    public DateTime Date { get; set; } = DateTime.Now;

    [Range(1, int.MaxValue, ErrorMessage = "Choisissez une consultation.")]
    [Display(Name = "Consultation")]
    public int ConsultationId { get; set; }
    public Consultation? Consultation { get; set; }
    public ICollection<OrdonnanceMedicament> Medicaments { get; set; } = new List<OrdonnanceMedicament>();
}
