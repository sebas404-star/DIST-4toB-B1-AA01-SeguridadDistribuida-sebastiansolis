using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using Notificaciones.Api.Settings;

namespace Notificaciones.Api.Services;

public class CorreoService : ICorreoService
{
    private readonly SmtpSettings _settings;

    public CorreoService(IOptions<SmtpSettings> options)
    {
        _settings = options.Value;
    }

    public async Task EnviarAsync(string destinatario, string asunto, string mensajeHtml)
    {
        // Armamos el correo
        using var mensaje = new MailMessage();
        mensaje.From = new MailAddress(_settings.Remitente, _settings.NombreRemitente);
        mensaje.To.Add(destinatario);
        mensaje.Subject = asunto;
        mensaje.Body = mensajeHtml;
        mensaje.IsBodyHtml = true;

        // Nos conectamos al servidor SMTP y lo enviamos
        using var smtp = new SmtpClient(_settings.Host, _settings.Port);
        smtp.EnableSsl = true;
        smtp.Credentials = new NetworkCredential(_settings.Usuario, _settings.Password);

        await smtp.SendMailAsync(mensaje);
    }
}