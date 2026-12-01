using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Usuarios.Api.Migrations;

/// <inheritdoc />
public partial class _20261130053436_Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Perfiles",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UsuarioId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Correo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Telefono = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Ciudad = table.Column<string>(type: "nvarchar(max)", nullable: true),
                FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Perfiles", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Perfiles_UsuarioId",
            table: "Perfiles",
            column: "UsuarioId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Perfiles");
    }
}
