using ExpandedAuthTest.Api.Data;
using ExpandedAuthTest.Api.Domain;
using ExpandedAuthTest.Auth;
using ExpandedAuthTest.Auth.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Net.Sockets;

namespace ExpandedAuthTest.Api.Startup;

public sealed class DevelopmentDataInitializer(
    IServiceScopeFactory serviceScopeFactory,
    IHostEnvironment hostEnvironment,
    ILogger<DevelopmentDataInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!hostEnvironment.IsDevelopment())
        {
            return;
        }

        await ExecuteWithRetryAsync(async () =>
        {
            await using var scope = serviceScopeFactory.CreateAsyncScope();
            var authDbContext = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
            var inventoryDbContext = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();

            var authPendingMigrations = (await authDbContext.Database.GetPendingMigrationsAsync(cancellationToken)).ToArray();
            var inventoryPendingMigrations = (await inventoryDbContext.Database.GetPendingMigrationsAsync(cancellationToken)).ToArray();
            logger.LogInformation(
                "Applying migrations. Auth pending: {AuthCount}. Inventory pending: {InventoryCount}.",
                authPendingMigrations.Length,
                inventoryPendingMigrations.Length);

            await authDbContext.Database.MigrateAsync(cancellationToken);
            await inventoryDbContext.Database.MigrateAsync(cancellationToken);

            await SeedAuthAsync(authDbContext, cancellationToken);
            await SeedInventoryAsync(inventoryDbContext, cancellationToken);
            logger.LogInformation("Development data initialization completed.");
        }, cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task ExecuteWithRetryAsync(Func<Task> operation, CancellationToken cancellationToken)
    {
        const int maxAttempts = 8;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                await operation();
                return;
            }
            catch (Exception ex) when (attempt < maxAttempts && IsTransientDbStartupError(ex))
            {
                var delay = TimeSpan.FromSeconds(Math.Min(2 * attempt, 10));
                logger.LogWarning(ex, "Database not ready yet (attempt {Attempt}/{MaxAttempts}). Retrying in {Delay}s.", attempt, maxAttempts, delay.TotalSeconds);
                await Task.Delay(delay, cancellationToken);
            }
        }
    }

    private static bool IsTransientDbStartupError(Exception ex)
    {
        if (ex is TimeoutException or EndOfStreamException or IOException or SocketException or NpgsqlException)
        {
            return true;
        }

        if (ex is PostgresException pg && pg.SqlState is "57P03" or "53300" or "08006" or "08001")
        {
            return true;
        }

        return ex.InnerException is not null && IsTransientDbStartupError(ex.InnerException);
    }

    private static async Task SeedAuthAsync(AuthDbContext db, CancellationToken cancellationToken)
    {
        if (await db.Customers.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        var customerA = new Customer { Id = SeedData.CustomerAId, Name = "Northwind Foods", ExternalCustomerId = SeedData.CustomerAId.ToString(), CreatedAt = now };
        var customerB = new Customer { Id = SeedData.CustomerBId, Name = "Contoso Dining", ExternalCustomerId = SeedData.CustomerBId.ToString(), CreatedAt = now };

        var managerA = new AuthUser { Id = SeedData.ManagerAUserId, ExternalSubject = SeedData.ManagerASubject, Email = "manager.a@example.com", DisplayName = "Manager A", CreatedAt = now };
        var staffA = new AuthUser { Id = SeedData.StaffAUserId, ExternalSubject = SeedData.StaffASubject, Email = "staff.a@example.com", DisplayName = "Staff A", CreatedAt = now };
        var managerB = new AuthUser { Id = SeedData.ManagerBUserId, ExternalSubject = SeedData.ManagerBSubject, Email = "manager.b@example.com", DisplayName = "Manager B", CreatedAt = now };

        var locationA1 = new ExpandedAuthTest.Auth.Entities.Location { Id = SeedData.LocationA1Id, CustomerId = customerA.Id, Code = "NW-001", Name = "Northwind - Downtown", CreatedAt = now };
        var locationA2 = new ExpandedAuthTest.Auth.Entities.Location { Id = SeedData.LocationA2Id, CustomerId = customerA.Id, Code = "NW-002", Name = "Northwind - Airport", CreatedAt = now };
        var locationB1 = new ExpandedAuthTest.Auth.Entities.Location { Id = SeedData.LocationB1Id, CustomerId = customerB.Id, Code = "CT-001", Name = "Contoso - Midtown", CreatedAt = now };

        db.Customers.AddRange(customerA, customerB);
        db.Users.AddRange(managerA, staffA, managerB);
        db.CustomerUsers.AddRange(
            new CustomerUser { CustomerId = customerA.Id, UserId = managerA.Id, CreatedAt = now },
            new CustomerUser { CustomerId = customerA.Id, UserId = staffA.Id, CreatedAt = now },
            new CustomerUser { CustomerId = customerB.Id, UserId = managerB.Id, CreatedAt = now });
        db.Locations.AddRange(locationA1, locationA2, locationB1);
        db.LocationManagers.AddRange(
            new LocationManager { LocationId = locationA1.Id, UserId = managerA.Id, CreatedAt = now },
            new LocationManager { LocationId = locationA2.Id, UserId = managerA.Id, CreatedAt = now },
            new LocationManager { LocationId = locationB1.Id, UserId = managerB.Id, CreatedAt = now });

        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedInventoryAsync(InventoryDbContext db, CancellationToken cancellationToken)
    {
        if (await db.InventoryEntries.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        var draft = new InventoryEntry
        {
            Id = Guid.NewGuid(),
            CustomerId = SeedData.CustomerAId,
            LocationId = SeedData.LocationA1Id,
            CreatedByUserId = SeedData.StaffAUserId,
            Status = InventoryStatus.Draft,
            CreatedAt = now.AddHours(-8),
            UpdatedAt = now.AddHours(-8),
            Items =
            [
                new InventoryEntryItem { Id = Guid.NewGuid(), ItemName = "Tomatoes", Quantity = 25, Unit = "kg" },
                new InventoryEntryItem { Id = Guid.NewGuid(), ItemName = "Olive Oil", Quantity = 8, Unit = "L" }
            ]
        };

        var submitted = new InventoryEntry
        {
            Id = Guid.NewGuid(),
            CustomerId = SeedData.CustomerAId,
            LocationId = SeedData.LocationA2Id,
            CreatedByUserId = SeedData.StaffAUserId,
            Status = InventoryStatus.Submitted,
            CreatedAt = now.AddHours(-6),
            UpdatedAt = now.AddHours(-3),
            Items =
            [
                new InventoryEntryItem { Id = Guid.NewGuid(), ItemName = "Chicken Breast", Quantity = 42, Unit = "kg" }
            ]
        };

        var validated = new InventoryEntry
        {
            Id = Guid.NewGuid(),
            CustomerId = SeedData.CustomerBId,
            LocationId = SeedData.LocationB1Id,
            CreatedByUserId = SeedData.ManagerBUserId,
            Status = InventoryStatus.Validated,
            ValidatedByUserId = SeedData.ManagerBUserId,
            ValidatedAt = now.AddHours(-1),
            CreatedAt = now.AddHours(-5),
            UpdatedAt = now.AddHours(-1),
            Items =
            [
                new InventoryEntryItem { Id = Guid.NewGuid(), ItemName = "Rice", Quantity = 60, Unit = "kg" }
            ]
        };

        db.InventoryEntries.AddRange(draft, submitted, validated);
        await db.SaveChangesAsync(cancellationToken);
    }

    private static class SeedData
    {
        public static readonly Guid CustomerAId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        public static readonly Guid CustomerBId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

        public static readonly Guid ManagerAUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        public static readonly Guid StaffAUserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        public static readonly Guid ManagerBUserId = Guid.Parse("33333333-3333-3333-3333-333333333333");

        public const string ManagerASubject = "seed-manager-a";
        public const string StaffASubject = "seed-staff-a";
        public const string ManagerBSubject = "seed-manager-b";

        public static readonly Guid LocationA1Id = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001");
        public static readonly Guid LocationA2Id = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000002");
        public static readonly Guid LocationB1Id = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000001");
    }
}
