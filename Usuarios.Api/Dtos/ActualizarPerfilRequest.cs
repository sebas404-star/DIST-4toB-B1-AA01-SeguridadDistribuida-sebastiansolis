using System.ComponentModel.DataAnnotations;

namespace Usuarios.Api.Dtos;

// Solo estos campos son editables. El correo y el UsuarioId NO se pueden cambiar aquí.
public class ActualizarPerfilRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Nombre { get; set; } = string.Empty;

    [Phone]
    public string? Telefono { get; set; }

    [StringLength(60)]
    public string? Ciudad { get; set; }
}