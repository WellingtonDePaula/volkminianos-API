using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VolkminianosAPI.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarFavoritos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PontosFavoritos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    PontoId = table.Column<int>(type: "int", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PontosFavoritos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PontosFavoritos_Pontos_PontoId",
                        column: x => x.PontoId,
                        principalTable: "Pontos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PontosFavoritos_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "RotasFavoritas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    OrigemPontoId = table.Column<int>(type: "int", nullable: false),
                    DestinoPontoId = table.Column<int>(type: "int", nullable: false),
                    Apelido = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CriadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RotasFavoritas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RotasFavoritas_Pontos_DestinoPontoId",
                        column: x => x.DestinoPontoId,
                        principalTable: "Pontos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RotasFavoritas_Pontos_OrigemPontoId",
                        column: x => x.OrigemPontoId,
                        principalTable: "Pontos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RotasFavoritas_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_PontosFavoritos_PontoId",
                table: "PontosFavoritos",
                column: "PontoId");

            migrationBuilder.CreateIndex(
                name: "IX_PontosFavoritos_UsuarioId_PontoId",
                table: "PontosFavoritos",
                columns: new[] { "UsuarioId", "PontoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RotasFavoritas_DestinoPontoId",
                table: "RotasFavoritas",
                column: "DestinoPontoId");

            migrationBuilder.CreateIndex(
                name: "IX_RotasFavoritas_OrigemPontoId",
                table: "RotasFavoritas",
                column: "OrigemPontoId");

            migrationBuilder.CreateIndex(
                name: "IX_RotasFavoritas_UsuarioId_OrigemPontoId_DestinoPontoId",
                table: "RotasFavoritas",
                columns: new[] { "UsuarioId", "OrigemPontoId", "DestinoPontoId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PontosFavoritos");

            migrationBuilder.DropTable(
                name: "RotasFavoritas");
        }
    }
}
