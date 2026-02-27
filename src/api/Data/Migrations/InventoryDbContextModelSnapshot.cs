using ExpandedAuthTest.Api.Data;
using ExpandedAuthTest.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace ExpandedAuthTest.Api.Data.Migrations;

[DbContext(typeof(InventoryDbContext))]
partial class InventoryDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema("inventory")
            .HasAnnotation("ProductVersion", "10.0.0");

        modelBuilder.Entity("ExpandedAuthTest.Api.Domain.InventoryEntry", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<Guid>("CreatedByUserId").HasColumnType("uuid");
            b.Property<Guid>("CustomerId").HasColumnType("uuid");
            b.Property<Guid>("LocationId").HasColumnType("uuid");
            b.Property<int>("Status").HasColumnType("integer");
            b.Property<DateTimeOffset>("UpdatedAt").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset?>("ValidatedAt").HasColumnType("timestamp with time zone");
            b.Property<Guid?>("ValidatedByUserId").HasColumnType("uuid");
            b.HasKey("Id");
            b.HasIndex("CreatedByUserId", "Status");
            b.HasIndex("CustomerId", "LocationId");
            b.ToTable("inventory_entries", "inventory");
        });

        modelBuilder.Entity("ExpandedAuthTest.Api.Domain.InventoryEntryItem", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<Guid>("EntryId").HasColumnType("uuid");
            b.Property<string>("ItemName").IsRequired().HasMaxLength(200).HasColumnType("character varying(200)");
            b.Property<string>("Notes").HasColumnType("text");
            b.Property<decimal>("Quantity").HasPrecision(18, 2).HasColumnType("numeric(18,2)");
            b.Property<string>("Unit").IsRequired().HasMaxLength(50).HasColumnType("character varying(50)");
            b.HasKey("Id");
            b.HasIndex("EntryId");
            b.ToTable("inventory_entry_items", "inventory");
        });

        modelBuilder.Entity("ExpandedAuthTest.Api.Domain.InventoryEntryItem", b =>
        {
            b.HasOne("ExpandedAuthTest.Api.Domain.InventoryEntry", null)
                .WithMany("Items")
                .HasForeignKey("EntryId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });
    }
}
