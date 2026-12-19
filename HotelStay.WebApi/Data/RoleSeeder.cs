using Domain.Constants;
using Infrastructure.Data;
using Microsoft.AspNetCore.Identity;

namespace WebApi.Data;

public static class RoleSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("RoleSeeder");

        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var email = config["Admin:Email"];
        var password = config["Admin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Admin:Email / Admin:Password are not configured: the first administrator was not created.");
            return;
        }

        if (await userManager.FindByEmailAsync(email) is null)
        {
            var admin = new AppUser { UserName = email, Email = email, FullName = "Administrator" };
            var result = await userManager.CreateAsync(admin, password);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, Roles.Admin);
            else
                logger.LogError("Failed to create the administrator: {Errors}",
                    string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}
