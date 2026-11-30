using Microsoft.EntityFrameworkCore;
using Notificaciones.Api.Models;

namespace Notificaciones.Api.Data;

// El DbContext es el "puente" entre el código C# y la base de datos.
public class NotificacionesDbContext : DbContext
{
    public NotificacionesDbContext(DbContextOptions<NotificacionesDbContext> options)
        : base(options)
    {
    }

    // Cada DbSet se convierte en una tabla
    public DbSet<EnvioCorreo> EnviosCorreo { get; set; }
}