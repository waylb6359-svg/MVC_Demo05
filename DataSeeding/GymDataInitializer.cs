using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage;
using MVC_Demo05.Contexts;
using MVC_Demo05.Entities;

namespace MVC_Demo05.DataSeeding;
using MVC_Demo05.Contexts;

public static class GymDataInitializer
{
    public static async Task SeedAsync(GymDbContext db, string folderPath, CancellationToken ct = default)
    {
        if (await db.Plans.AnyAsync(ct)) return;
        var plans = await LoadJsonAsync<PlanSeed>(folderPath, "plans.json", ct);
        db.Plans.AddRange(plans.Select(p => new Plan
        {
            Name = p.Name,
            Description = p.Description,
            DurationDays = p.DurationDays,
            Price = p.Price,
            IsActive = p.IsActive
        }));
        await db.SaveChangesAsync(ct);
    }

    private static async Task<List<T>> LoadJsonAsync<T>(string folderPath, string fileName, CancellationToken ct)
    {
        var filePath = Path.Combine(folderPath, fileName);
        if (!File.Exists(filePath)) throw new FileNotFoundException("Seed file not found.", filePath);
        var json = await File.ReadAllTextAsync(filePath, ct);
        return JsonSerializer.Deserialize<List<T>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? new List<T>();
    }

    public static async Task MigrateAsync(GymDbContext db, CancellationToken ct = default)
    {
        var creator = db.GetService<IRelationalDatabaseCreator>();
        if (!await creator.ExistsAsync(ct))
        {
            await db.Database.MigrateAsync(ct);
            return;
        }
        if (await creator.HasTablesAsync(ct)
            && !(await db.Database.GetAppliedMigrationsAsync(ct)).Any())
        {
            await RecordExistingDatabaseAsync(db, ct);
        }
        if ((await db.Database.GetPendingMigrationsAsync(ct)).Any())
            await db.Database.MigrateAsync(ct);
    }

    private static async Task RecordExistingDatabaseAsync(GymDbContext db, CancellationToken ct)
    {
        var expected = new Dictionary<string, string[]>
        {
            ["Members"] = ["Id", "Name", "Email", "Phone", "DateOfBirth", "Gender", "BuildingNumber", "Street", "City", "Photo"],
            ["Plans"] = ["Id", "Name", "Description", "DurationDays", "Price", "IsActive"],
            ["Trainers"] = ["Id", "Name", "Email", "Phone", "DateOfBirth", "Gender", "Specialties", "BuildingNumber", "Street", "City", "HireDate"],
            ["Memberships"] = ["Id", "MemberId", "PlanId", "StartDate", "DurationDays", "CancelledAt"],
            ["Sessions"] = ["Id", "Description", "TrainerId", "StartDate", "EndDate", "Capacity"]
        };
        await db.Database.OpenConnectionAsync(ct);
        try
        {
            var columns = await db.Database.GetDbConnection().GetSchemaAsync("Columns", ct);
            foreach (var (table, names) in expected)
            {
                var actual = columns.Rows.Cast<System.Data.DataRow>()
                    .Where(r => (string)r["TABLE_NAME"] == table)
                    .Select(r => (string)r["COLUMN_NAME"])
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
                if (!actual.SetEquals(names))
                    throw new InvalidOperationException("The existing database differs from the initial migration. Review its schema before migrating.");
            }
            var migration = db.Database.GetMigrations().First();
            var history = db.GetService<IHistoryRepository>();
            await db.Database.ExecuteSqlRawAsync(history.GetCreateIfNotExistsScript(), ct);
            await db.Database.ExecuteSqlRawAsync(history.GetInsertScript(new HistoryRow(migration, "10.0.0")), ct);
        }
        finally
        {
            await db.Database.CloseConnectionAsync();
        }
    }
}


