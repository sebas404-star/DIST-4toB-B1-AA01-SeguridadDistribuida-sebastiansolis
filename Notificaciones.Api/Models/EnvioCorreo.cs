namespace Notificaciones.Api.Models;

// Esta clase representa la tabla EnviosCorreo en la base de datos.
// Aquí NO guardamos tokens ni contraseñas (lo pide el PDF).
public class EnvioCorreo
{
    public int Id { get; set; }
    public string UsuarioId { get; set; } = string.Empty;   // el mismo Id que usa Auth.Api
    public string Destinatario { get; set; } = string.Empty;
    public string Asunto { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;        // Bienvenida, Recuperacion...
    public string Estado { get; set; } = string.Empty;      // Enviado o Fallido
    public string? MensajeError { get; set; }               // solo si falló
    public DateTime FechaEnvio { get; set; } = DateTime.UtcNow;
}