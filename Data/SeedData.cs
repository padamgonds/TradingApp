using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Trading_App.Models;

namespace Trading_App.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();
        await SeedEquitiesAsync(db);

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        const string adminEmail = "admin@trading.local";
        const string adminPassword = "Admin@12345";

        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(admin, adminPassword);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Could not seed the default admin user.");
            }
        }

        if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }
    }

    private static async Task SeedEquitiesAsync(ApplicationDbContext db)
    {
        if (await db.Equities.AnyAsync())
        {
            return;
        }

        db.Equities.AddRange(
            new Equity { Symbol = "AAPL", Name = "Apple Inc.", LastPrice = 189.98m },
            new Equity { Symbol = "MSFT", Name = "Microsoft Corporation", LastPrice = 421.50m },
            new Equity { Symbol = "GOOGL", Name = "Alphabet Inc.", LastPrice = 174.40m },
            new Equity { Symbol = "AMZN", Name = "Amazon.com Inc.", LastPrice = 182.31m },
            new Equity { Symbol = "TSLA", Name = "Tesla Inc.", LastPrice = 179.24m },
            new Equity { Symbol = "NVDA", Name = "NVIDIA Corporation", LastPrice = 924.79m });

        await db.SaveChangesAsync();
    }
}
