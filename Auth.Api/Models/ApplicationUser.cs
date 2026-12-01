using Microsoft.AspNetCore.Identity;

namespace Auth.Api.Models;

// IdentityUser ya trae Email, PasswordHash, bloqueo, etc.
public class ApplicationUser : IdentityUser
{
    public string Nombre { get; set; } = string.Empty;

    // Empieza en false: solo se activa cuando el perfil se creó bien en Usuarios.Api
    public bool Habilitado { get; set; } = false;

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}