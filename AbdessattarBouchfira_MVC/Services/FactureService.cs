using AbdessattarBouchfira_MVC.Data;
using Microsoft.EntityFrameworkCore;

namespace AbdessattarBouchfira_MVC.Services;

public class FactureService : IFactureService
{
    private readonly ApplicationDbContext _context;

    public FactureService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<decimal> ObtenirTotalPayeAsync() => await _context.Factures
        .Where(f => f.Statut == "Payée")
        .SumAsync(f => (decimal?)f.Montant) ?? 0m;

    public async Task<decimal> ObtenirTotalImpayeeAsync() => await _context.Factures
        .Where(f => f.Statut == "Non payée")
        .SumAsync(f => (decimal?)f.Montant) ?? 0m;

    public async Task<bool> MarquerCommePayeeAsync(int factureId)
    {
        var facture = await _context.Factures.FindAsync(factureId);
        if (facture == null)
            return false;

        facture.Statut = "Payée";
        await _context.SaveChangesAsync();
        return true;
    }
}
