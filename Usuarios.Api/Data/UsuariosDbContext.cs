using Microsoft.EntityFrameworkCore;
using Usuarios.Api.Models;

namespace Usuarios.Api.Data;

public class UsuariosDbContext : DbContext
{
    public UsuariosDbContext(DbContextOptions<UsuariosDbContext> options) : base(options)
    {
    }

    public DbSet<Perfil> Perfiles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Un usuario solo puede tener UN perfil: UsuarioId no se puede repetir
        modelBuilder.Entity<Perfil>()
            .HasIndex(p => p.UsuarioId)
            .IsUnique();
    }
}