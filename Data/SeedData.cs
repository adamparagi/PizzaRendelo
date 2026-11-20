using Microsoft.AspNetCore.Identity;

namespace PizzaRendelo.Data;

public static class SeedData
{
    // Indításkor létrehozza az Admin szerepkört és az első admin fiókot, ha még nincsenek meg.
    // Többször is lefuthat (minden indításkor), mert mindig előbb megnézi, mi létezik már.
    public static async Task InitializeAsync(IServiceProvider services)
    {
        // Indításkor nincs HTTP-kérés, a RoleManager és a UserManager viszont kérésenként él
        // (mint a DbContext), ezért kézzel nyitunk egy hatókört (scope).
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("SeedData");

        if (!await roleManager.RoleExistsAsync(Roles.Admin))
        {
            await roleManager.CreateAsync(new IdentityRole(Roles.Admin));
        }

        var email = config["Seed:AdminEmail"] ?? "admin@pizzarendelo.local";

        // A jelszó a user-secrets tárolóból jön, nem a kódból és nem az appsettings.json-ból,
        // így nem kerülhet fel a GitHubra.
        var password = config["Seed:AdminPassword"];

        var admin = await userManager.FindByEmailAsync(email);
        if (admin is null)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("Nincs beállítva admin jelszó (Seed:AdminPassword), ezért az admin fiók nem jött létre.");
                return;
            }

            admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, password);
            if (!result.Succeeded)
            {
                logger.LogError("Az admin fiók létrehozása nem sikerült: {Errors}",
                    string.Join("; ", result.Errors.Select(e => e.Description)));
                return;
            }
        }

        if (!await userManager.IsInRoleAsync(admin, Roles.Admin))
        {
            await userManager.AddToRoleAsync(admin, Roles.Admin);
        }
    }
}
