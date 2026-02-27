using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpandedAuthTest.Api.Data.Migrations;

[Microsoft.EntityFrameworkCore.Infrastructure.DbContext(typeof(InventoryDbContext))]
[Migration("202602270002_InitialInventorySchema")]
public partial class InitialInventorySchema : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(name: "inventory");

        migrationBuilder.CreateTable(
            name: "inventory_entries",
            schema: "inventory",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                LocationId = table.Column<Guid>(type: "uuid", nullable: false),
                CreatedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                ValidatedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                ValidatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_inventory_entries", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "inventory_entry_items",
            schema: "inventory",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                EntryId = table.Column<Guid>(type: "uuid", nullable: false),
                ItemName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Quantity = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                Notes = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_inventory_entry_items", x => x.Id);
                table.ForeignKey(
                    name: "FK_inventory_entry_items_inventory_entries_EntryId",
                    column: x => x.EntryId,
                    principalSchema: "inventory",
                    principalTable: "inventory_entries",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_inventory_entries_CreatedByUserId_Status",
            schema: "inventory",
            table: "inventory_entries",
            columns: new[] { "CreatedByUserId", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_inventory_entries_CustomerId_LocationId",
            schema: "inventory",
            table: "inventory_entries",
            columns: new[] { "CustomerId", "LocationId" });

        migrationBuilder.CreateIndex(
            name: "IX_inventory_entry_items_EntryId",
            schema: "inventory",
            table: "inventory_entry_items",
            column: "EntryId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "inventory_entry_items", schema: "inventory");
        migrationBuilder.DropTable(name: "inventory_entries", schema: "inventory");
    }
}
