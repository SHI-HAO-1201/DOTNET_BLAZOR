using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorXe_Xemay.Features.Shared.Migrations;

public partial class AddColorToOrderItems : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "MauSac", table: "ChiTietDonHangs", type: "nvarchar(40)",
            maxLength: 40, nullable: false, defaultValue: "");
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropColumn(name: "MauSac", table: "ChiTietDonHangs");

}
