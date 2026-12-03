using System.Security.Claims;
using System.Text;
using Auth.Api.Models;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Auth.Api.Services;

public class TokenService : ITokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config)
    {
        _config = config;
    }

    public (string Token, DateTime ExpiraEnUtc) GenerarToken(ApplicationUser usuario, IList<string> roles)
    {
        // La clave secreta sale de los User Secrets, nunca del código
        var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var credenciales = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256);

        // Claims = datos que viajan dentro del token
        var claims = new List<Claim>
        {
            new Claim("sub", usuario.Id),                    // id del usuario (UsuarioId)
            new Claim("email", usuario.Email!),
            new Claim("jti", Guid.NewGuid().ToString())      // id único del token
        };

        foreach (var rol in roles)
        {
            claims.Add(new Claim("role", rol));
        }

        // Vigencia limitada (lo pide el PDF)
        var minutos = int.Parse(_config["Jwt:ExpiraMinutos"] ?? "60");
        var expira = DateTime.UtcNow.AddMinutes(minutos);

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expira,
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"],
            SigningCredentials = credenciales
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return (token, expira);
    }
}