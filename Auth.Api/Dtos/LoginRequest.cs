using System.ComponentModel.DataAnnotations;

namespace Auth.Api.Dtos;

public class LoginRequest
{
    [Required]
    [EmailAddress]
    public string Correo { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}