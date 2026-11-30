namespace Notificaciones.Api.Settings;

// Aquí se cargan los datos del servidor de correo desde la configuración
public class SmtpSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Remitente { get; set; } = string.Empty;
    public string NombreRemitente { get; set; } = string.Empty;
}