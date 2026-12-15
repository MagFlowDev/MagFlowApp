using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MagFlow.EF.Migrations.CompanyDb
{
    /// <inheritdoc />
    public partial class Update9 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedById",
                table: "OrderTypes",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<int>(
                name: "Kind",
                table: "OrderTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "ContractorId",
                table: "Orders",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "OriginalOrderId",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlannedCompletionDate",
                table: "Orders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlannedMaterialDeliveryDate",
                table: "Orders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PlannedReceiptDate",
                table: "Orders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PlannedWarehouseId",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RemovedAt",
                table: "Orders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RentalFrom",
                table: "Orders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RentalTo",
                table: "Orders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderTypes_Kind",
                table: "OrderTypes",
                column: "Kind",
                unique: true,
                filter: "[Kind] <> 0");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OriginalOrderId",
                table: "Orders",
                column: "OriginalOrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_PlannedWarehouseId",
                table: "Orders",
                column: "PlannedWarehouseId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Orders_OriginalOrderId",
                table: "Orders",
                column: "OriginalOrderId",
                principalTable: "Orders",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Warehouses_PlannedWarehouseId",
                table: "Orders",
                column: "PlannedWarehouseId",
                principalTable: "Warehouses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [Orders] WHERE [ContractorId] IS NULL)
                   OR EXISTS (SELECT 1 FROM [OrderTypes] WHERE [CreatedById] IS NULL)
                    THROW 51000, 'Existing order data requires the nullable relationships introduced by Update9.', 1;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Orders_OriginalOrderId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Warehouses_PlannedWarehouseId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_OrderTypes_Kind",
                table: "OrderTypes");

            migrationBuilder.DropIndex(
                name: "IX_Orders_OriginalOrderId",
                table: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Orders_PlannedWarehouseId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Kind",
                table: "OrderTypes");

            migrationBuilder.DropColumn(
                name: "OriginalOrderId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PlannedCompletionDate",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PlannedMaterialDeliveryDate",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PlannedReceiptDate",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PlannedWarehouseId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "RemovedAt",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "RentalFrom",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "RentalTo",
                table: "Orders");

            migrationBuilder.AlterColumn<Guid>(
                name: "CreatedById",
                table: "OrderTypes",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ContractorId",
                table: "Orders",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
