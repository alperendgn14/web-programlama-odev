using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetKlinik.Web.Data.Migrations;

/// <inheritdoc />
public partial class _20261208103102_DomainModelleriEklendi : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "AdSoyad",
            table: "AspNetUsers",
            type: "TEXT",
            maxLength: 100,
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateTable(
            name: "EvcilHayvanlar",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Ad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Tur = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                Irk = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                DogumTarihi = table.Column<DateOnly>(type: "TEXT", nullable: false),
                Kilo = table.Column<double>(type: "REAL", nullable: false),
                FotografYolu = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                SahipId = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EvcilHayvanlar", x => x.Id);
                table.ForeignKey(
                    name: "FK_EvcilHayvanlar_AspNetUsers_SahipId",
                    column: x => x.SahipId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Klinikler",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Ad = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                Adres = table.Column<string>(type: "TEXT", maxLength: 300, nullable: true),
                Telefon = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                AcilisSaati = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                KapanisSaati = table.Column<TimeOnly>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Klinikler", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AsiKayitları",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                AsiAdi = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                YapildigiTarih = table.Column<DateOnly>(type: "TEXT", nullable: false),
                SonrakiDozTarihi = table.Column<DateOnly>(type: "TEXT", nullable: true),
                EvcilHayvanId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AsiKayitları", x => x.Id);
                table.ForeignKey(
                    name: "FK_AsiKayitları_EvcilHayvanlar_EvcilHayvanId",
                    column: x => x.EvcilHayvanId,
                    principalTable: "EvcilHayvanlar",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Hizmetler",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Ad = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Aciklama = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                SureDakika = table.Column<int>(type: "INTEGER", nullable: false),
                Ucret = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                KlinikId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Hizmetler", x => x.Id);
                table.ForeignKey(
                    name: "FK_Hizmetler_Klinikler_KlinikId",
                    column: x => x.KlinikId,
                    principalTable: "Klinikler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Veterinerler",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                AdSoyad = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                UzmanlikAlani = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                KlinikId = table.Column<int>(type: "INTEGER", nullable: false),
                KullaniciId = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Veterinerler", x => x.Id);
                table.ForeignKey(
                    name: "FK_Veterinerler_AspNetUsers_KullaniciId",
                    column: x => x.KullaniciId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Veterinerler_Klinikler_KlinikId",
                    column: x => x.KlinikId,
                    principalTable: "Klinikler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "HizmetVeteriner",
            columns: table => new
            {
                HizmetlerId = table.Column<int>(type: "INTEGER", nullable: false),
                VeterinerlerId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_HizmetVeteriner", x => new { x.HizmetlerId, x.VeterinerlerId });
                table.ForeignKey(
                    name: "FK_HizmetVeteriner_Hizmetler_HizmetlerId",
                    column: x => x.HizmetlerId,
                    principalTable: "Hizmetler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_HizmetVeteriner_Veterinerler_VeterinerlerId",
                    column: x => x.VeterinerlerId,
                    principalTable: "Veterinerler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Randevular",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                EvcilHayvanId = table.Column<int>(type: "INTEGER", nullable: false),
                VeterinerId = table.Column<int>(type: "INTEGER", nullable: false),
                HizmetId = table.Column<int>(type: "INTEGER", nullable: false),
                BaslangicZamani = table.Column<DateTime>(type: "TEXT", nullable: false),
                SureDakika = table.Column<int>(type: "INTEGER", nullable: false),
                Ucret = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                Durum = table.Column<int>(type: "INTEGER", nullable: false),
                MuayeneNotu = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                OlusturulmaTarihi = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Randevular", x => x.Id);
                table.ForeignKey(
                    name: "FK_Randevular_EvcilHayvanlar_EvcilHayvanId",
                    column: x => x.EvcilHayvanId,
                    principalTable: "EvcilHayvanlar",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Randevular_Hizmetler_HizmetId",
                    column: x => x.HizmetId,
                    principalTable: "Hizmetler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Randevular_Veterinerler_VeterinerId",
                    column: x => x.VeterinerId,
                    principalTable: "Veterinerler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "VeterinerMusaitlikleri",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                VeterinerId = table.Column<int>(type: "INTEGER", nullable: false),
                HaftaninGunu = table.Column<int>(type: "INTEGER", nullable: false),
                BaslangicSaati = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                BitisSaati = table.Column<TimeOnly>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VeterinerMusaitlikleri", x => x.Id);
                table.ForeignKey(
                    name: "FK_VeterinerMusaitlikleri_Veterinerler_VeterinerId",
                    column: x => x.VeterinerId,
                    principalTable: "Veterinerler",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AsiKayitları_EvcilHayvanId",
            table: "AsiKayitları",
            column: "EvcilHayvanId");

        migrationBuilder.CreateIndex(
            name: "IX_EvcilHayvanlar_SahipId",
            table: "EvcilHayvanlar",
            column: "SahipId");

        migrationBuilder.CreateIndex(
            name: "IX_Hizmetler_KlinikId",
            table: "Hizmetler",
            column: "KlinikId");

        migrationBuilder.CreateIndex(
            name: "IX_HizmetVeteriner_VeterinerlerId",
            table: "HizmetVeteriner",
            column: "VeterinerlerId");

        migrationBuilder.CreateIndex(
            name: "IX_Randevular_EvcilHayvanId",
            table: "Randevular",
            column: "EvcilHayvanId");

        migrationBuilder.CreateIndex(
            name: "IX_Randevular_HizmetId",
            table: "Randevular",
            column: "HizmetId");

        migrationBuilder.CreateIndex(
            name: "IX_Randevular_VeterinerId",
            table: "Randevular",
            column: "VeterinerId");

        migrationBuilder.CreateIndex(
            name: "IX_Veterinerler_KlinikId",
            table: "Veterinerler",
            column: "KlinikId");

        migrationBuilder.CreateIndex(
            name: "IX_Veterinerler_KullaniciId",
            table: "Veterinerler",
            column: "KullaniciId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_VeterinerMusaitlikleri_VeterinerId",
            table: "VeterinerMusaitlikleri",
            column: "VeterinerId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AsiKayitları");

        migrationBuilder.DropTable(
            name: "HizmetVeteriner");

        migrationBuilder.DropTable(
            name: "Randevular");

        migrationBuilder.DropTable(
            name: "VeterinerMusaitlikleri");

        migrationBuilder.DropTable(
            name: "EvcilHayvanlar");

        migrationBuilder.DropTable(
            name: "Hizmetler");

        migrationBuilder.DropTable(
            name: "Veterinerler");

        migrationBuilder.DropTable(
            name: "Klinikler");

        migrationBuilder.DropColumn(
            name: "AdSoyad",
            table: "AspNetUsers");
    }
}
