using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MagFlow.EF.Migrations.CompanyDb
{
    /// <inheritdoc />
    public partial class Update10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [OrderItems] WHERE [OrderId1] IS NOT NULL AND [OrderId1] <> [OrderId])
                    THROW 51000, 'Conflicting OrderItems.OrderId and OrderId1. Resolve the order assignments before Update10.', 1;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Orders_OrderId1",
                table: "OrderItems");

            migrationBuilder.DropIndex(name: "IX_OrderItems_OrderId1", table: "OrderItems");
            migrationBuilder.DropColumn(name: "OrderId1", table: "OrderItems");
            migrationBuilder.AddColumn<int>(name: "WarehouseId", table: "OrderItems", type: "int", nullable: true);
            migrationBuilder.CreateIndex(name: "IX_OrderItems_WarehouseId", table: "OrderItems", column: "WarehouseId");

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletionDate",
                table: "OrderItems",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ItemId",
                table: "OrderItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PurchasePrice",
                table: "OrderItems",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RowId",
                table: "OrderItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SectorId",
                table: "OrderItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SellingPrice",
                table: "OrderItems",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ServiceValue",
                table: "OrderItems",
                type: "decimal(18,4)",
                precision: 18,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SlotId",
                table: "OrderItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SourceOrderItemId",
                table: "OrderItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UnitId",
                table: "OrderItems",
                type: "int",
                nullable: true);

            // Existing prices were per unit. Preserve the exact calculation for historical lines.
            migrationBuilder.Sql("""
                EXEC(N'UPDATE i SET [UnitId] = p.[UnitId],
                    [PurchasePrice] = CASE WHEN t.[Kind] = 1 THEN i.[Price] END,
                    [SellingPrice] = CASE WHEN t.[Kind] IN (2, 4, 7) THEN i.[Price] END
                FROM [OrderItems] i
                INNER JOIN [Products] p ON p.[Id] = i.[ProductId]
                INNER JOIN [Orders] o ON o.[Id] = i.[OrderId]
                INNER JOIN [OrderTypes] t ON t.[Id] = o.[OrderTypeId];');
                """);

            migrationBuilder.CreateTable(
                name: "OrderItemParameters",
                columns: table => new
                {
                    OrderItemId = table.Column<int>(type: "int", nullable: false),
                    ParameterId = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItemParameters", x => new { x.OrderItemId, x.ParameterId });
                    table.ForeignKey(
                        name: "FK_OrderItemParameters_CustomParameters_ParameterId",
                        column: x => x.ParameterId,
                        principalTable: "CustomParameters",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_OrderItemParameters_OrderItems_OrderItemId",
                        column: x => x.OrderItemId,
                        principalTable: "OrderItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ItemId",
                table: "OrderItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_RowId",
                table: "OrderItems",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_SectorId",
                table: "OrderItems",
                column: "SectorId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_SlotId",
                table: "OrderItems",
                column: "SlotId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_SourceOrderItemId",
                table: "OrderItems",
                column: "SourceOrderItemId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_UnitId",
                table: "OrderItems",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItemParameters_ParameterId",
                table: "OrderItemParameters",
                column: "ParameterId");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Items_ItemId",
                table: "OrderItems",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_OrderItems_SourceOrderItemId",
                table: "OrderItems",
                column: "SourceOrderItemId",
                principalTable: "OrderItems",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Units_UnitId",
                table: "OrderItems",
                column: "UnitId",
                principalTable: "Units",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_WarehouseSectorRowSlots_SlotId",
                table: "OrderItems",
                column: "SlotId",
                principalTable: "WarehouseSectorRowSlots",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_WarehouseSectorRows_RowId",
                table: "OrderItems",
                column: "RowId",
                principalTable: "WarehouseSectorRows",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_WarehouseSectors_SectorId",
                table: "OrderItems",
                column: "SectorId",
                principalTable: "WarehouseSectors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Warehouses_WarehouseId",
                table: "OrderItems",
                column: "WarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Items_ItemId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_OrderItems_SourceOrderItemId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Units_UnitId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_WarehouseSectorRowSlots_SlotId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_WarehouseSectorRows_RowId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_WarehouseSectors_SectorId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Warehouses_WarehouseId",
                table: "OrderItems");

            migrationBuilder.DropTable(
                name: "OrderItemParameters");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_ItemId",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_RowId",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_SectorId",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_SlotId",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_SourceOrderItemId",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_UnitId",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "CompletionDate",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "PurchasePrice",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "RowId",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "SectorId",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "SellingPrice",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "ServiceValue",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "SlotId",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "SourceOrderItemId",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "UnitId",
                table: "OrderItems");

            migrationBuilder.DropIndex(name: "IX_OrderItems_WarehouseId", table: "OrderItems");
            migrationBuilder.DropColumn(name: "WarehouseId", table: "OrderItems");
            migrationBuilder.AddColumn<int>(name: "OrderId1", table: "OrderItems", type: "int", nullable: true);
            migrationBuilder.Sql("EXEC(N'UPDATE [OrderItems] SET [OrderId1] = [OrderId];');");
            migrationBuilder.CreateIndex(name: "IX_OrderItems_OrderId1", table: "OrderItems", column: "OrderId1");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Orders_OrderId1",
                table: "OrderItems",
                column: "OrderId1",
                principalTable: "Orders",
                principalColumn: "Id");
        }
    }
}
