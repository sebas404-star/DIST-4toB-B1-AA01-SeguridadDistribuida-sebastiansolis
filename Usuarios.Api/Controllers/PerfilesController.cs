using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Usuarios.Api.Data;
using Usuarios.Api.Dtos;
using Usuarios.Api.Filters;
using Usuarios.Api.Models;

namespace Usuarios.Api.Controllers;

[ApiController]
[Route("api/perfiles")]
public class PerfilesController : ControllerBase
{
    private readonly UsuariosDbContext _db;

    public PerfilesController(UsuariosDbContext db)
    {
        _db = db;
    }

    // Lo llama Auth.Api cuando alguien se registra (protegido con la ApiKey de servicio)
    [HttpPost]
    [ServiceFilter(typeof(ApiKeyFilter))]
    public async Task<IActionResult> Crear([FromBody] CrearPerfilRequest request)
    {
        var yaExiste = await _db.Perfiles.AnyAsync(p => p.UsuarioId == request.UsuarioId);
        if (yaExiste)
        {
            return Conflict(new { mensaje = "El perfil ya existe." });
        }

        var perfil = new Perfil
        {
            UsuarioId = request.UsuarioId,
            Nombre = request.Nombre,
            Correo = request.Correo
        };

        _db.Perfiles.Add(perfil);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerPorUsuarioId), new { usuarioId = perfil.UsuarioId }, Convertir(perfil));
    }

    // Ver MI perfil: el UsuarioId sale del JWT, no de lo que mande el cliente
    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> ObtenerMiPerfil()
    {
        var miId = User.FindFirst("sub")?.Value;
        if (miId == null) return Unauthorized();

        var perfil = await _db.Perfiles.FirstOrDefaultAsync(p => p.UsuarioId == miId);
        if (perfil == null) return NotFound(new { mensaje = "Perfil no encontrado." });

        return Ok(Convertir(perfil));
    }

    // Ver un perfil por id: solo si el id es el mio
    [HttpGet("{usuarioId}")]
    [Authorize]
    public async Task<IActionResult> ObtenerPorUsuarioId(string usuarioId)
    {
        var miId = User.FindFirst("sub")?.Value;

        if (usuarioId != miId)
        {
            return Forbid();   // 403: el perfil es de otra persona
        }

        var perfil = await _db.Perfiles.FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);
        if (perfil == null) return NotFound(new { mensaje = "Perfil no encontrado." });

        return Ok(Convertir(perfil));
    }

    // Editar MI perfil (solo nombre, telefono y ciudad)
    [HttpPut("me")]
    [Authorize]
    public async Task<IActionResult> ActualizarMiPerfil([FromBody] ActualizarPerfilRequest request)
    {
        var miId = User.FindFirst("sub")?.Value;
        if (miId == null) return Unauthorized();

        var perfil = await _db.Perfiles.FirstOrDefaultAsync(p => p.UsuarioId == miId);
        if (perfil == null) return NotFound(new { mensaje = "Perfil no encontrado." });

        perfil.Nombre = request.Nombre;
        perfil.Telefono = request.Telefono;
        perfil.Ciudad = request.Ciudad;
        perfil.FechaActualizacion = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return Ok(Convertir(perfil));
    }

    // Método auxiliar: pasa de la entidad al DTO de respuesta
    private static PerfilResponse Convertir(Perfil p)
    {
        return new PerfilResponse
        {
            UsuarioId = p.UsuarioId,
            Nombre = p.Nombre,
            Correo = p.Correo,
            Telefono = p.Telefono,
            Ciudad = p.Ciudad
        };
    }
}