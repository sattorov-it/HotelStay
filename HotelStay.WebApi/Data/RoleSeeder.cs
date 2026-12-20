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
        var phone = new string((config[$"{section}:Phone"] ?? "").Where(char.IsDigit).ToArray());
        var email = config[$"{section}:Email"];
        var password = config[$"{section}:Password"];
        if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("{Section}:Phone / {Section}:Password are not configured: the user was not created.", section);
            return;
        }

        // сначала ищем по телефону, потом по старому email (пользователь мог быть создан раньше)
        var existing = await userManager.FindByNameAsync(phone);
        if (existing is null && !string.IsNullOrWhiteSpace(email))
            existing = await userManager.FindByEmailAsync(email);

        if (existing is not null)
        {
            // вход теперь по телефону: переносим старого пользователя на телефон
            if (existing.UserName != phone)
            {
                existing.UserName = phone;
                existing.PhoneNumber = phone;
                await userManager.UpdateAsync(existing);
            }

            // и проверяем, что у него нужная роль
            if (!await userManager.IsInRoleAsync(existing, role))
            {
                var oldRoles = await userManager.GetRolesAsync(existing);
                if (oldRoles.Count > 0)
                    await userManager.RemoveFromRolesAsync(existing, oldRoles);
                await userManager.AddToRoleAsync(existing, role);
            }
            return;
        }

        // email остаётся только для писем (например, ежедневный отчёт), входят по телефону
        var user = new AppUser { UserName = phone, PhoneNumber = phone, Email = email, FullName = fullName };
        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(user, role);
        else
            logger.LogError("Failed to create the user {Phone}: {Errors}",
                phone, string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}