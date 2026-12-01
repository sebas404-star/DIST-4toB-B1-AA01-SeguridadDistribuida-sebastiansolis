using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Usuarios.Api.Filters;

public class ApiKeyFilter : IAuthorizationFilter
{
    private readonly IConfiguration _config;

    public ApiKeyFilter(IConfiguration config)
    {
        _config = config;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var claveEsperada = _config["ServicioInterno:ApiKey"];
        

        if (string.IsNullOrEmpty(claveEsperada))
        {
            context.Result = new StatusCodeResult(500);
            return;
        }

        if (!context.HttpContext.Request.Headers.TryGetValue("X-Api-Key", out var claveRecibida))

        {

            context.Result = new UnauthorizedResult();
            return;
        }
        
        var bytesEsperados = Encoding.UTF8.GetBytes(claveEsperada);
        var bytesRecibidos = Encoding.UTF8.GetBytes(claveRecibida.ToString());

        if (!CryptographicOperations.FixedTimeEquals(bytesEsperados, bytesRecibidos))
        {
            context.Result = new UnauthorizedResult();
        }
    }
}