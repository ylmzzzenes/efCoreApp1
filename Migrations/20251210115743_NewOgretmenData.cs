using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace efCoreApp1.Migrations
{
    /// <inheritdoc />
    public partial class NewOgretmenData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KursKayitlari_KursKayitlari_KursKayitKayitId",
                table: "KursKayitlari");

            migrationBuilder.DropIndex(
                name: "IX_KursKayitlari_KursKayitKayitId",
                table: "KursKayitlari");

            migrationBuilder.DropColumn(
                name: "KursKayitKayitId",
                table: "KursKayitlari");

            migrationBuilder.AddColumn<int>(
                name: "OgretmenId",
                table: "Kurslar",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Ogretmenler",
                columns: table => new
                {
                    OgretmenId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Soyad = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Eposta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BaslamaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ogretmenler", x => x.OgretmenId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Kurslar_OgretmenId",
                table: "Kurslar",
                column: "OgretmenId");

            migrationBuilder.AddForeignKey(
                name: "FK_Kurslar_Ogretmenler_OgretmenId",
                table: "Kurslar",
                column: "OgretmenId",
                principalTable: "Ogretmenler",
                principalColumn: "OgretmenId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Kurslar_Ogretmenler_OgretmenId",
                table: "Kurslar");

            migrationBuilder.DropTable(
                name: "Ogretmenler");

            migrationBuilder.DropIndex(
                name: "IX_Kurslar_OgretmenId",
                table: "Kurslar");

            migrationBuilder.DropColumn(
                name: "OgretmenId",
                table: "Kurslar");

            migrationBuilder.AddColumn<int>(
                name: "KursKayitKayitId",
                table: "KursKayitlari",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_KursKayitlari_KursKayitKayitId",
                table: "KursKayitlari",
                column: "KursKayitKayitId");

            migrationBuilder.AddForeignKey(
                name: "FK_KursKayitlari_KursKayitlari_KursKayitKayitId",
                table: "KursKayitlari",
                column: "KursKayitKayitId",
                principalTable: "KursKayitlari",
                principalColumn: "KayitId");
        }
    }
}
