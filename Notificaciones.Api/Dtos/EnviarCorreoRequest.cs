using System.ComponentModel.DataAnnotations;

namespace Notificaciones.Api.Dtos;

// Datos que Auth.Api nos manda para enviar un correo
public class EnviarCorreoRequest
{
    [Required]
    public string UsuarioId { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Destinatario { get; set; } = string.Empty;

    [Required]
    public string Asunto { get; set; } = string.Empty;

    [Required]
    public string Mensaje { get; set; } = string.Empty;   // contenido HTML del correo

    [Required]
    public string Tipo { get; set; } = string.Empty;      // Bienvenida, Recuperacion...
}