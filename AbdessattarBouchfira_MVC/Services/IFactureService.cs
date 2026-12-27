namespace AbdessattarBouchfira_MVC.Services;

public interface IFactureService
{
    Task<decimal> ObtenirTotalPayeAsync();
    Task<decimal> ObtenirTotalImpayeeAsync();
    Task<bool> MarquerCommePayeeAsync(int factureId);
}
