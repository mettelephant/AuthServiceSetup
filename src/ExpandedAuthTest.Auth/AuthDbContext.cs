using ExpandedAuthTest.Auth.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExpandedAuthTest.Auth;

public sealed class AuthDbContext(DbContextOptions<AuthDbContext> options) : DbContext(options)
{
    public const string Schema = "auth";

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<AuthUser> Users => Set<AuthUser>();
    public DbSet<CustomerUser> CustomerUsers => Set<CustomerUser>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<LocationManager> LocationManagers => Set<LocationManager>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("customers");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.ExternalCustomerId).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => x.ExternalCustomerId).IsUnique();
        });

        modelBuilder.Entity<AuthUser>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ExternalSubject).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
            entity.Property(x => x.DisplayName).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => x.ExternalSubject).IsUnique();
        });

        modelBuilder.Entity<CustomerUser>(entity =>
        {
            entity.ToTable("customer_users");
            entity.HasKey(x => new { x.CustomerId, x.UserId });
            entity.HasIndex(x => x.UserId);
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.ToTable("locations");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => new { x.CustomerId, x.Code }).IsUnique();
            entity.HasIndex(x => x.CustomerId);
        });

        modelBuilder.Entity<LocationManager>(entity =>
        {
            entity.ToTable("location_managers");
            entity.HasKey(x => new { x.LocationId, x.UserId });
            entity.HasIndex(x => x.UserId);
        });
    }
}
