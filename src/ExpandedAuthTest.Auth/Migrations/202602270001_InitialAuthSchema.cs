using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpandedAuthTest.Auth.Migrations;

[Microsoft.EntityFrameworkCore.Infrastructure.DbContext(typeof(AuthDbContext))]
[Migration("202602270001_InitialAuthSchema")]
public partial class InitialAuthSchema : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "auth");

        migrationBuilder.CreateTable(
            name: "customers",
            schema: "auth",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                ExternalCustomerId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_customers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "users",
            schema: "auth",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ExternalSubject = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                DisplayName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "customer_users",
            schema: "auth",
            columns: table => new
            {
                CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_customer_users", x => new { x.CustomerId, x.UserId });
            });

        migrationBuilder.CreateTable(
            name: "locations",
            schema: "auth",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_locations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "location_managers",
            schema: "auth",
            columns: table => new
            {
                LocationId = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_location_managers", x => new { x.LocationId, x.UserId });
            });

        migrationBuilder.CreateIndex(
            name: "IX_customer_users_UserId",
            schema: "auth",
            table: "customer_users",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_customers_ExternalCustomerId",
            schema: "auth",
            table: "customers",
            column: "ExternalCustomerId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_location_managers_UserId",
            schema: "auth",
            table: "location_managers",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_locations_CustomerId",
            schema: "auth",
            table: "locations",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_locations_CustomerId_Code",
            schema: "auth",
            table: "locations",
            columns: new[] { "CustomerId", "Code" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_users_ExternalSubject",
            schema: "auth",
            table: "users",
            column: "ExternalSubject",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "customer_users", schema: "auth");
        migrationBuilder.DropTable(name: "customers", schema: "auth");
        migrationBuilder.DropTable(name: "location_managers", schema: "auth");
        migrationBuilder.DropTable(name: "locations", schema: "auth");
        migrationBuilder.DropTable(name: "users", schema: "auth");
    }
}
