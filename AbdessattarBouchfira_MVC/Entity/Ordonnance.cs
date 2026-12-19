using System.ComponentModel.DataAnnotations.Schema;

namespace AbdessattarBouchfira_MVC.Entity;

[Table("Ordonnance")]
public class Ordonnance
{
    public int Id { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public int ConsultationId { get; set; }
    public Consultation? Consultation { get; set; }
    public ICollection<OrdonnanceMedicament> Medicaments { get; set; } = new List<OrdonnanceMedicament>();
}
