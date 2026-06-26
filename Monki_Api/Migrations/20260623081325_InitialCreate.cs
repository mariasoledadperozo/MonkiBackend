using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Monki_Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    id = table.Column<string>(type: "text", nullable: false),
                    nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    apellidos = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    sexo = table.Column<int>(type: "integer", nullable: true),
                    estudios = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Mazos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    usuario = table.Column<string>(type: "text", nullable: false),
                    nombre = table.Column<string>(type: "text", nullable: false),
                    descripcion = table.Column<string>(type: "text", nullable: true),
                    fechaExaminacion = table.Column<DateOnly>(type: "date", nullable: true),
                    UsuarioModelid = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mazos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Mazos_Usuarios_UsuarioModelid",
                        column: x => x.UsuarioModelid,
                        principalTable: "Usuarios",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Tarjetas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    mazoId = table.Column<int>(type: "integer", nullable: false),
                    frente = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    reverso = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    foto = table.Column<string>(type: "text", nullable: true),
                    ProximaRevision = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Intervalo = table.Column<int>(type: "integer", nullable: false),
                    Facilidad = table.Column<float>(type: "real", nullable: false),
                    VecesRevisada = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tarjetas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tarjetas_Mazos_mazoId",
                        column: x => x.mazoId,
                        principalTable: "Mazos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Mazos_UsuarioModelid",
                table: "Mazos",
                column: "UsuarioModelid");

            migrationBuilder.CreateIndex(
                name: "IX_Tarjetas_mazoId",
                table: "Tarjetas",
                column: "mazoId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tarjetas");

            migrationBuilder.DropTable(
                name: "Mazos");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
