using Microsoft.AspNetCore.Identity;

namespace AbdessattarBouchfira_MVC.Data;

public static class IdentitySeeder
{
    private static readonly string[] Roles = { "Admin", "Secretaire", "Medecin" };
    private const string AdminEmail = "admin@cabinet.ma";
    private const string AdminPassword = "Admin123";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                EnsureSuccess(result, $"création du rôle {role}");
            }
        }

        var admin = await userManager.FindByEmailAsync(AdminEmail);
        if (admin == null)
        {
            admin = new IdentityUser
            {
                UserName = AdminEmail,
                Email = AdminEmail,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(admin, AdminPassword);
            EnsureSuccess(createResult, "création du compte administrateur");
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            var roleResult = await userManager.AddToRoleAsync(admin, "Admin");
            EnsureSuccess(roleResult, "attribution du rôle Admin");
        }
    }

    private static void EnsureSuccess(IdentityResult result, string operation)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Échec de l'opération Identity ({operation}) : {errors}");
        }
    }
}
