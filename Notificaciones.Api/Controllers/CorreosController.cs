using Microsoft.AspNetCore.Mvc;
using Notificaciones.Api.Data;
using Notificaciones.Api.Dtos;
using Notificaciones.Api.Filters;
using Notificaciones.Api.Models;
using Notificaciones.Api.Services;

namespace Notificaciones.Api.Controllers;

[ApiController]
[Route("api/correos")]
[ServiceFilter(typeof(ApiKeyFilter))]   // solo entra quien tenga la clave de servicio
public class CorreosController : ControllerBase
{
    private readonly NotificacionesDbContext _db;
    private readonly ICorreoService _correoService;
    private readonly ILogger<CorreosController> _logger;

    public CorreosController(NotificacionesDbContext db, ICorreoService correoService,
        ILogger<CorreosController> logger)
    {
        _db = db;
        _correoService = correoService;
        _logger = logger;
    }

    [HttpPost("enviar")]
    public async Task<IActionResult> Enviar([FromBody] EnviarCorreoRequest request)
    {
        // Preparamos el registro del envío (sin guardar el mensaje, porque puede tener un token)
        var envio = new EnvioCorreo
        {
            UsuarioId = request.UsuarioId,
            Destinatario = request.Destinatario,
            Asunto = request.Asunto,
            Tipo = request.Tipo
        };

        try
        {
            await _correoService.EnviarAsync(request.Destinatario, request.Asunto, request.Mensaje);
            envio.Estado = "Enviado";
        }
        catch (Exception ex)
        {
            envio.Estado = "Fallido";
            envio.MensajeError = ex.GetType().Name;   // solo el tipo de error, nada sensible
            _logger.LogError("Fallo el envio de correo tipo {Tipo}: {Error}", request.Tipo, ex.GetType().Name);
        }

        // Guardamos el resultado en NotificacionesDB, haya salido bien o mal
        _db.EnviosCorreo.Add(envio);
        await _db.SaveChangesAsync();

        if (envio.Estado == "Fallido")
        {
            return StatusCode(500, new { mensaje = "No se pudo enviar el correo." });
        }

        return Ok(new { mensaje = "Correo enviado.", envioId = envio.Id });
    }
}