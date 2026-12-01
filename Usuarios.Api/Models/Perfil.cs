namespace Usuarios.Api.Models;

// Esta clase es la tabla Perfiles de UsuariosDB
public class Perfil
{
    public int Id { get; set; }
    public string UsuarioId { get; set; } = string.Empty;  // Id que viene de Auth.Api (sin clave foránea)
    public string Nombre { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Ciudad { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaActualizacion { get; set; }
}