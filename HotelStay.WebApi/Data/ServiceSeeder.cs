using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Data;

public static class ServiceSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // готовые услуги отеля; цены можно поменять на странице «Услуги»
        var list = new List<(string Name, decimal Price)>
        {
            ("Сауна (1 час)", 150),
            ("Бассейн (1 визит)", 50),
            ("Спортзал (1 визит)", 40),
            ("Завтрак", 60),
            ("Трансфер из аэропорта", 200),
            ("Прачечная (1 комплект)", 80),
            ("Массаж (1 час)", 250),
            ("Парковка (1 сутки)", 30)
        };

        // добавляем только те услуги, которых ещё нет по названию
        foreach (var (name, price) in list)
        {
            if (!await db.Services.AnyAsync(s => s.Name == name))
                db.Services.Add(new Service { Name = name, Price = price });
        }

        await db.SaveChangesAsync();
    }
}
