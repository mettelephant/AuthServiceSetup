using ExpandedAuthTest.Api.Domain;
using Microsoft.EntityFrameworkCore;

namespace ExpandedAuthTest.Api.Data;

public sealed class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
{
    public const string Schema = "inventory";

    public DbSet<InventoryEntry> InventoryEntries => Set<InventoryEntry>();
    public DbSet<InventoryEntryItem> InventoryEntryItems => Set<InventoryEntryItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        modelBuilder.Entity<InventoryEntry>(entity =>
        {
            entity.ToTable("inventory_entries");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Status).HasConversion<int>();
            entity.HasIndex(x => new { x.CustomerId, x.LocationId });
            entity.HasIndex(x => new { x.CreatedByUserId, x.Status });
            entity.HasMany(x => x.Items)
                .WithOne()
                .HasForeignKey(x => x.EntryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InventoryEntryItem>(entity =>
        {
            entity.ToTable("inventory_entry_items");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ItemName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Unit).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Quantity).HasPrecision(18, 2);
            entity.HasIndex(x => x.EntryId);
        });
    }
}
