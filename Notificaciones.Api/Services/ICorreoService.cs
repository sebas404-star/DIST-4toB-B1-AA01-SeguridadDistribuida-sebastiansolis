namespace Notificaciones.Api.Services;

public interface ICorreoService
{
    Task EnviarAsync(string destinatario, string asunto, string mensajeHtml);
}