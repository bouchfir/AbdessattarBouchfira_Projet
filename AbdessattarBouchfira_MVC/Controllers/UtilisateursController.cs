using AbdessattarBouchfira_MVC.Data;
using AbdessattarBouchfira_MVC.Entity;
using AbdessattarBouchfira_MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AbdessattarBouchfira_MVC.Controllers;

[Authorize(Roles = "Admin")]
public class UtilisateursController : Controller
{
    private static readonly string[] RolesDisponibles = { "Admin", "Secretaire", "Medecin" };

    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _context;

    public UtilisateursController(UserManager<IdentityUser> userManager, ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    // GET: Utilisateurs
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var medecins = await _context.Medecins.ToListAsync();
        var items = new List<UtilisateurListItemViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var medecin = medecins.FirstOrDefault(m => m.UserId == user.Id);
            items.Add(new UtilisateurListItemViewModel
            {
                Id = user.Id,
                Email = user.Email ?? user.UserName ?? string.Empty,
                Role = roles.Count == 0 ? "(aucun rôle)" : string.Join(", ", roles),
                MedecinNom = medecin == null ? null : $"Dr {medecin.Nom} {medecin.Prenom}"
            });
        }

        return View(items);
    }

    private async Task LoadListsAsync(string userId, string? selectedRole, int? selectedMedecinId)
    {
        ViewData["Role"] = new SelectList(RolesDisponibles, selectedRole);

        var medecins = await _context.Medecins
            .Where(m => m.UserId == null || m.UserId == userId)
            .OrderBy(m => m.Nom)
            .ThenBy(m => m.Prenom)
            .ToListAsync();
        ViewData["MedecinId"] = new SelectList(
            medecins.Select(m => new { m.Id, Texte = $"Dr {m.Nom} {m.Prenom}" }),
            "Id", "Texte", selectedMedecinId);
    }

    // GET: Utilisateurs/Edit/5
    public async Task<IActionResult> Edit(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return NotFound();

        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var roles = await _userManager.GetRolesAsync(user);
        var selectedRole = RolesDisponibles.FirstOrDefault(role => roles.Contains(role)) ?? string.Empty;
        var medecin = await _context.Medecins.FirstOrDefaultAsync(m => m.UserId == user.Id);
        var model = new UtilisateurEditViewModel
        {
            Id = user.Id,
            Email = user.Email ?? user.UserName ?? string.Empty,
            Role = selectedRole,
            MedecinId = medecin?.Id
        };

        await LoadListsAsync(user.Id, model.Role, model.MedecinId);
        return View(model);
    }

    // POST: Utilisateurs/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UtilisateurEditViewModel model)
    {
        if (id != model.Id) return NotFound();

        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (!RolesDisponibles.Contains(model.Role))
        {
            ModelState.AddModelError(nameof(model.Role), "Choisissez un rôle valide.");
        }

        var isCurrentAdmin = string.Equals(_userManager.GetUserId(User), user.Id, StringComparison.Ordinal)
            && await _userManager.IsInRoleAsync(user, "Admin");
        if (isCurrentAdmin && model.Role != "Admin")
        {
            TempData["Erreur"] = "Vous ne pouvez pas retirer votre propre rôle Admin.";
            ModelState.AddModelError(nameof(model.Role), TempData["Erreur"]!.ToString()!);
        }

        Medecin? medecinSelectionne = null;
        if (model.Role == "Medecin")
        {
            if (model.MedecinId == null)
            {
                ModelState.AddModelError(nameof(model.MedecinId), "Choisissez la fiche médecin à lier à ce compte.");
            }
            else
            {
                medecinSelectionne = await _context.Medecins.FirstOrDefaultAsync(m => m.Id == model.MedecinId);
                if (medecinSelectionne == null)
                {
                    ModelState.AddModelError(nameof(model.MedecinId), "La fiche médecin choisie n'existe pas.");
                }
                else if (medecinSelectionne.UserId != null && medecinSelectionne.UserId != user.Id)
                {
                    ModelState.AddModelError(nameof(model.MedecinId), "Cette fiche médecin est déjà liée à un autre compte.");
                }
            }
        }
        else
        {
            model.MedecinId = null;
        }

        if (!ModelState.IsValid)
        {
            await LoadListsAsync(user.Id, model.Role, model.MedecinId);
            return View(model);
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        await using var transaction = await _context.Database.BeginTransactionAsync();

        if (currentRoles.Count > 0)
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
            {
                await transaction.RollbackAsync();
                AddIdentityErrors(removeResult);
                await LoadListsAsync(user.Id, model.Role, model.MedecinId);
                return View(model);
            }
        }

        var addResult = await _userManager.AddToRoleAsync(user, model.Role);
        if (!addResult.Succeeded)
        {
            await transaction.RollbackAsync();
            AddIdentityErrors(addResult);
            await LoadListsAsync(user.Id, model.Role, model.MedecinId);
            return View(model);
        }

        var ancienMedecin = await _context.Medecins.FirstOrDefaultAsync(m => m.UserId == user.Id);
        if (ancienMedecin != null &&
            (model.Role != "Medecin" || ancienMedecin.Id != model.MedecinId))
        {
            ancienMedecin.UserId = null;
        }

        if (model.Role == "Medecin" && medecinSelectionne != null)
        {
            medecinSelectionne.UserId = user.Id;
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Utilisateurs/Delete/5
    public async Task<IActionResult> Delete(string? id)
    {
        if (string.IsNullOrWhiteSpace(id)) return NotFound();

        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var medecin = await _context.Medecins.FirstOrDefaultAsync(m => m.UserId == user.Id);
        ViewData["MedecinNom"] = medecin == null ? null : $"Dr {medecin.Nom} {medecin.Prenom}";
        return View(user);
    }

    // POST: Utilisateurs/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (string.Equals(_userManager.GetUserId(User), user.Id, StringComparison.Ordinal))
        {
            TempData["Erreur"] = "Vous ne pouvez pas supprimer votre propre compte.";
            return RedirectToAction(nameof(Index));
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var medecin = await _context.Medecins.FirstOrDefaultAsync(m => m.UserId == user.Id);
            if (medecin != null)
            {
                medecin.UserId = null;
                await _context.SaveChangesAsync();
            }

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Count > 0)
            {
                var rolesResult = await _userManager.RemoveFromRolesAsync(user, roles);
                if (!rolesResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    TempData["Erreur"] = "Impossible de retirer les rôles du compte : "
                        + string.Join("; ", rolesResult.Errors.Select(error => error.Description));
                    return RedirectToAction(nameof(Index));
                }
            }

            var claims = await _userManager.GetClaimsAsync(user);
            if (claims.Count > 0)
            {
                var claimsResult = await _userManager.RemoveClaimsAsync(user, claims);
                if (!claimsResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    TempData["Erreur"] = "Impossible de retirer les autorisations du compte : "
                        + string.Join("; ", claimsResult.Errors.Select(error => error.Description));
                    return RedirectToAction(nameof(Index));
                }
            }

            var logins = await _userManager.GetLoginsAsync(user);
            foreach (var login in logins)
            {
                var loginResult = await _userManager.RemoveLoginAsync(user, login.LoginProvider, login.ProviderKey);
                if (!loginResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    TempData["Erreur"] = "Impossible de retirer une connexion externe du compte : "
                        + string.Join("; ", loginResult.Errors.Select(error => error.Description));
                    return RedirectToAction(nameof(Index));
                }
            }

            var tokens = await _context.UserTokens.Where(token => token.UserId == user.Id).ToListAsync();
            _context.UserTokens.RemoveRange(tokens);
            await _context.SaveChangesAsync();

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                await transaction.RollbackAsync();
                TempData["Erreur"] = "La suppression du compte a échoué : "
                    + string.Join("; ", result.Errors.Select(error => error.Description));
                return RedirectToAction(nameof(Index));
            }

            await transaction.CommitAsync();
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            TempData["Erreur"] = "La suppression du compte a échoué en raison de données encore liées. Aucune modification n'a été conservée.";
            return RedirectToAction(nameof(Index));
        }
    }

    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}
