using System.ComponentModel.DataAnnotations;

namespace Usuarios.Api.Dtos;

public class CrearPerfilRequest
{
    [Required]
    public string UsuarioId { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Correo { get; set; } = string.Empty;
}