using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Notificaciones.Api.Filters;

// Este filtro revisa la clave de servicio ANTES de entrar al controlador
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

        // Si el servidor no tiene clave configurada, es un error nuestro
        if (string.IsNullOrEmpty(claveEsperada))
        {
            context.Result = new StatusCodeResult(500);
            return;
        }

        // Si no mandan el header, 401
        if (!context.HttpContext.Request.Headers.TryGetValue("X-Api-Key", out var claveRecibida))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        // Comparación segura (evita ataques por tiempo de respuesta)
        var bytesEsperados = Encoding.UTF8.GetBytes(claveEsperada);
        var bytesRecibidos = Encoding.UTF8.GetBytes(claveRecibida.ToString());

        if (!CryptographicOperations.FixedTimeEquals(bytesEsperados, bytesRecibidos))
        {
            context.Result = new UnauthorizedResult();
        }
    }
}