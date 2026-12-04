using BlazorXe_Xemay.Features.Shared;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorXe_Xemay.Features.Shared.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261204120000_AllowGuestPointOfSale")]
public sealed class AllowGuestPointOfSale : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(
            name: "NguoiDungId",
            table: "DonHangs",
            type: "int",
            nullable: true,
            oldClrType: typeof(int),
            oldType: "int");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("UPDATE DonHangs SET NguoiDungId = (SELECT TOP (1) Id FROM AspNetUsers ORDER BY Id) WHERE NguoiDungId IS NULL;");
        migrationBuilder.AlterColumn<int>(
            name: "NguoiDungId",
            table: "DonHangs",
            type: "int",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);
    }
}
