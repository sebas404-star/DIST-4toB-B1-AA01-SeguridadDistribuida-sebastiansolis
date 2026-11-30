using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Notificaciones.Api.Migrations;

/// <inheritdoc />
public partial class _20261127235138_Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "EnviosCorreo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UsuarioId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Destinatario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Asunto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Tipo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                MensajeError = table.Column<string>(type: "nvarchar(max)", nullable: true),
                FechaEnvio = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EnviosCorreo", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "EnviosCorreo");
    }
}
