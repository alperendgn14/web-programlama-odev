using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetKlinik.Web.Data.Migrations;

/// <inheritdoc />
public partial class _20261210095707_ModelGuncellemesi : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_AsiKayitları_EvcilHayvanlar_EvcilHayvanId",
            table: "AsiKayitları");

        migrationBuilder.DropPrimaryKey(
            name: "PK_AsiKayitları",
            table: "AsiKayitları");

        migrationBuilder.RenameTable(
            name: "AsiKayitları",
            newName: "AsiKayitlari");

        migrationBuilder.RenameIndex(
            name: "IX_AsiKayitları_EvcilHayvanId",
            table: "AsiKayitlari",
            newName: "IX_AsiKayitlari_EvcilHayvanId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_AsiKayitlari",
            table: "AsiKayitlari",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_AsiKayitlari_EvcilHayvanlar_EvcilHayvanId",
            table: "AsiKayitlari",
            column: "EvcilHayvanId",
            principalTable: "EvcilHayvanlar",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_AsiKayitlari_EvcilHayvanlar_EvcilHayvanId",
            table: "AsiKayitlari");

        migrationBuilder.DropPrimaryKey(
            name: "PK_AsiKayitlari",
            table: "AsiKayitlari");

        migrationBuilder.RenameTable(
            name: "AsiKayitlari",
            newName: "AsiKayitları");

        migrationBuilder.RenameIndex(
            name: "IX_AsiKayitlari_EvcilHayvanId",
            table: "AsiKayitları",
            newName: "IX_AsiKayitları_EvcilHayvanId");

        migrationBuilder.AddPrimaryKey(
            name: "PK_AsiKayitları",
            table: "AsiKayitları",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_AsiKayitları_EvcilHayvanlar_EvcilHayvanId",
            table: "AsiKayitları",
            column: "EvcilHayvanId",
            principalTable: "EvcilHayvanlar",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
