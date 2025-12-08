using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace efCoreApp1.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateNew : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KursKayit_Kurslar_KursId",
                table: "KursKayit");

            migrationBuilder.DropPrimaryKey(
                name: "PK_KursKayit",
                table: "KursKayit");

            migrationBuilder.RenameTable(
                name: "KursKayit",
                newName: "KursKayitlari");

            migrationBuilder.RenameIndex(
                name: "IX_KursKayit_KursId",
                table: "KursKayitlari",
                newName: "IX_KursKayitlari_KursId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_KursKayitlari",
                table: "KursKayitlari",
                column: "KayitId");

            migrationBuilder.CreateTable(
                name: "Ogrenciler",
                columns: table => new
                {
                    OgrenciId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OgrenciAd = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OgrenciSoyad = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Eposta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ogrenciler", x => x.OgrenciId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KursKayitlari_OgrenciId",
                table: "KursKayitlari",
                column: "OgrenciId");

            migrationBuilder.AddForeignKey(
                name: "FK_KursKayitlari_Kurslar_KursId",
                table: "KursKayitlari",
                column: "KursId",
                principalTable: "Kurslar",
                principalColumn: "KursId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_KursKayitlari_Ogrenciler_OgrenciId",
                table: "KursKayitlari",
                column: "OgrenciId",
                principalTable: "Ogrenciler",
                principalColumn: "OgrenciId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KursKayitlari_Kurslar_KursId",
                table: "KursKayitlari");

            migrationBuilder.DropForeignKey(
                name: "FK_KursKayitlari_Ogrenciler_OgrenciId",
                table: "KursKayitlari");

            migrationBuilder.DropTable(
                name: "Ogrenciler");

            migrationBuilder.DropPrimaryKey(
                name: "PK_KursKayitlari",
                table: "KursKayitlari");

            migrationBuilder.DropIndex(
                name: "IX_KursKayitlari_OgrenciId",
                table: "KursKayitlari");

            migrationBuilder.RenameTable(
                name: "KursKayitlari",
                newName: "KursKayit");

            migrationBuilder.RenameIndex(
                name: "IX_KursKayitlari_KursId",
                table: "KursKayit",
                newName: "IX_KursKayit_KursId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_KursKayit",
                table: "KursKayit",
                column: "KayitId");

            migrationBuilder.AddForeignKey(
                name: "FK_KursKayit_Kurslar_KursId",
                table: "KursKayit",
                column: "KursId",
                principalTable: "Kurslar",
                principalColumn: "KursId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
