using Microsoft.Extensions.DependencyInjection;
using MVC_Demo05.Contexts;
using MVC_Demo05.DataSeeding;

namespace MVC_Demo05;

public static class ProgramExtensions
{
    public static async Task<WebApplication> MigrateAndSeedDataAsync(this WebApplication app, CancellationToken ct = default)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<GymDbContext>();
        await GymDataInitializer.MigrateAsync(db, ct);
        await GymDataInitializer.SeedAsync(db, Path.Combine(app.Environment.ContentRootPath, "DataSeeding"), ct);
        return app;
    }
}

