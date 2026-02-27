using ExpandedAuthTest.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace ExpandedAuthTest.Auth.Migrations;

[DbContext(typeof(AuthDbContext))]
partial class AuthDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema("auth")
            .HasAnnotation("ProductVersion", "10.0.0");

        modelBuilder.Entity("ExpandedAuthTest.Auth.Entities.AuthUser", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<string>("DisplayName").IsRequired().HasMaxLength(200).HasColumnType("character varying(200)");
            b.Property<string>("Email").IsRequired().HasMaxLength(320).HasColumnType("character varying(320)");
            b.Property<string>("ExternalSubject").IsRequired().HasMaxLength(200).HasColumnType("character varying(200)");
            b.Property<bool>("IsActive").HasColumnType("boolean");
            b.HasKey("Id");
            b.HasIndex("ExternalSubject").IsUnique();
            b.ToTable("users", "auth");
        });

        modelBuilder.Entity("ExpandedAuthTest.Auth.Entities.Customer", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<string>("ExternalCustomerId").IsRequired().HasMaxLength(200).HasColumnType("character varying(200)");
            b.Property<bool>("IsActive").HasColumnType("boolean");
            b.Property<string>("Name").IsRequired().HasMaxLength(200).HasColumnType("character varying(200)");
            b.HasKey("Id");
            b.HasIndex("ExternalCustomerId").IsUnique();
            b.ToTable("customers", "auth");
        });

        modelBuilder.Entity("ExpandedAuthTest.Auth.Entities.CustomerUser", b =>
        {
            b.Property<Guid>("CustomerId").HasColumnType("uuid");
            b.Property<Guid>("UserId").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<bool>("IsActive").HasColumnType("boolean");
            b.HasKey("CustomerId", "UserId");
            b.HasIndex("UserId");
            b.ToTable("customer_users", "auth");
        });

        modelBuilder.Entity("ExpandedAuthTest.Auth.Entities.Location", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
            b.Property<string>("Code").IsRequired().HasMaxLength(100).HasColumnType("character varying(100)");
            b.Property<Guid>("CustomerId").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.Property<bool>("IsActive").HasColumnType("boolean");
            b.Property<string>("Name").IsRequired().HasMaxLength(200).HasColumnType("character varying(200)");
            b.HasKey("Id");
            b.HasIndex("CustomerId");
            b.HasIndex("CustomerId", "Code").IsUnique();
            b.ToTable("locations", "auth");
        });

        modelBuilder.Entity("ExpandedAuthTest.Auth.Entities.LocationManager", b =>
        {
            b.Property<Guid>("LocationId").HasColumnType("uuid");
            b.Property<Guid>("UserId").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnType("timestamp with time zone");
            b.HasKey("LocationId", "UserId");
            b.HasIndex("UserId");
            b.ToTable("location_managers", "auth");
        });
    }
}
