using AbdessattarBouchfira_MVC.Entity;

namespace AbdessattarBouchfira_MVC.Services;

public class StatistiquesCabinet
{
    public int NombrePatients { get; set; }
    public int NombreMedecins { get; set; }
    public int RendezVousDuJour { get; set; }
    public int ConsultationsDuMois { get; set; }
    public int FacturesImpayeesNombre { get; set; }
    public decimal FacturesImpayeesTotal { get; set; }
    public decimal RevenusDuMois { get; set; }
    public List<RendezVous> ProchainsRendezVous { get; set; } = new();
}
