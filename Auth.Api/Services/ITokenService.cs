using Auth.Api.Models;

namespace Auth.Api.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiraEnUtc) GenerarToken(ApplicationUser usuario, IList<string> roles);
}