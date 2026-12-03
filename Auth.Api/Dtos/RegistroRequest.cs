using System.ComponentModel.DataAnnotations;

namespace Auth.Api.Dtos;

public class RegistroRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Correo { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    // Debe ser igual a Password (lo pide el PDF: "confirmación de contraseña")
    [Required]
    [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
    public string ConfirmarPassword { get; set; } = string.Empty;
}