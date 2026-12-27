namespace AbdessattarBouchfira_MVC.Services;

public interface IStatistiquesService
{
    Task<StatistiquesCabinet> ObtenirStatistiquesAsync();
}
