using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace hak_dal.Migrations
{
    public partial class yaz : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "kategoriler",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AktifMi = table.Column<bool>(nullable: false),
                    KTarih = table.Column<DateTime>(nullable: false),
                    DTarih = table.Column<DateTime>(nullable: true),
                    PlatformName = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kategoriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AktifMi = table.Column<bool>(nullable: false),
                    KTarih = table.Column<DateTime>(nullable: false),
                    DTarih = table.Column<DateTime>(nullable: true),
                    Name = table.Column<string>(nullable: true),
                    EMail = table.Column<string>(nullable: true),
                    Password = table.Column<string>(nullable: true),
                    yetkiler = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kullanicilar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tipler",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AktifMi = table.Column<bool>(nullable: false),
                    KTarih = table.Column<DateTime>(nullable: false),
                    DTarih = table.Column<DateTime>(nullable: true),
                    Type = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tipler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "sorular",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AktifMi = table.Column<bool>(nullable: false),
                    KTarih = table.Column<DateTime>(nullable: false),
                    DTarih = table.Column<DateTime>(nullable: true),
                    QuestionText = table.Column<string>(nullable: true),
                    Detail = table.Column<string>(nullable: true),
                    AnsweredVideoLink = table.Column<string>(nullable: true),
                    AnsweredDate = table.Column<DateTime>(nullable: false),
                    PlatformId = table.Column<int>(nullable: false),
                    platId = table.Column<int>(nullable: true),
                    UserId = table.Column<int>(nullable: false),
                    TypeId = table.Column<int>(nullable: false),
                    tipId = table.Column<int>(nullable: true),
                    SocialUserName = table.Column<string>(nullable: true),
                    durumu = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sorular", x => x.Id);
                    table.ForeignKey(
                        name: "FK_sorular_kullanicilar_UserId",
                        column: x => x.UserId,
                        principalTable: "kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_sorular_kategoriler_platId",
                        column: x => x.platId,
                        principalTable: "kategoriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sorular_tipler_tipId",
                        column: x => x.tipId,
                        principalTable: "tipler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_sorular_UserId",
                table: "sorular",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_sorular_platId",
                table: "sorular",
                column: "platId");

            migrationBuilder.CreateIndex(
                name: "IX_sorular_tipId",
                table: "sorular",
                column: "tipId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sorular");

            migrationBuilder.DropTable(
                name: "kullanicilar");

            migrationBuilder.DropTable(
                name: "kategoriler");

            migrationBuilder.DropTable(
                name: "tipler");
        }
    }
}
