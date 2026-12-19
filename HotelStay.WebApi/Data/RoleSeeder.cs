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

        // По одному готовому пользователю на каждую роль (данные берутся из appsettings.json)
        await CreateUserAsync(userManager, logger, config, "Admin", "Administrator", Roles.Admin);
        await CreateUserAsync(userManager, logger, config, "Manager", "Manager", Roles.Manager);
        await CreateUserAsync(userManager, logger, config, "Housekeeper", "Housekeeper", Roles.Housekeeper);
    }

    private static async Task CreateUserAsync(UserManager<AppUser> userManager, ILogger logger,
        IConfiguration config, string section, string fullName, string role)
    {
        var email = config[$"{section}:Email"];
        var password = config[$"{section}:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("{Section}:Email / {Section}:Password are not configured: the user was not created.", section);
            return;
        }

        if (await userManager.FindByEmailAsync(email) is not null)
            return;

        var user = new AppUser { UserName = email, Email = email, FullName = fullName };
        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(user, role);
        else
            logger.LogError("Failed to create the user {Email}: {Errors}",
                email, string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}