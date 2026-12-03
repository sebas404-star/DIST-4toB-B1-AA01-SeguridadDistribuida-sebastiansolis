using Auth.Api.Dtos;
using Auth.Api.Models;
using Auth.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;

    public AuthController(UserManager<ApplicationUser> userManager, ITokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    // ---------- REGISTRO ----------
    [HttpPost("registro")]
    public async Task<IActionResult> Registro([FromBody] RegistroRequest request)
    {
        // 1. Correo único
        var existente = await _userManager.FindByEmailAsync(request.Correo);
        if (existente != null)
        {
            return Conflict(new { mensaje = "El correo ya está registrado." });
        }

        // 2. Creamos el usuario. Identity guarda el HASH de la contraseña (PBKDF2), nunca el texto
        var usuario = new ApplicationUser
        {
            UserName = request.Correo,
            Email = request.Correo,
            Nombre = request.Nombre,
            Habilitado = true   // TEMPORAL: en la Fase 4 empieza en false y se activa
                                // solo si Usuarios.Api crea el perfil correctamente
        };

        var resultado = await _userManager.CreateAsync(usuario, request.Password);
        if (!resultado.Succeeded)
        {
            // Errores de validación de contraseña (muy corta, sin número, etc.)
            return BadRequest(new { errores = resultado.Errors.Select(e => e.Description) });
        }

        // 3. Todo registro público es Cliente (nunca Administrador)
        await _userManager.AddToRoleAsync(usuario, "Cliente");

        return StatusCode(201, new { mensaje = "Cuenta creada correctamente." });
    }

    // ---------- LOGIN ----------
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        // Mensaje genérico: no revelamos si el correo existe o no
        var credencialesInvalidas = new { mensaje = "Credenciales inválidas." };

        var usuario = await _userManager.FindByEmailAsync(request.Correo);
        if (usuario == null)
        {
            return Unauthorized(credencialesInvalidas);
        }

        // Si la cuenta está bloqueada por muchos intentos fallidos
        if (await _userManager.IsLockedOutAsync(usuario))
        {
            return Unauthorized(credencialesInvalidas);
        }

        // Verificamos la contraseña contra el hash
        var passwordCorrecta = await _userManager.CheckPasswordAsync(usuario, request.Password);
        if (!passwordCorrecta)
        {
            // Suma un intento fallido; al llegar a 5 la cuenta se bloquea 15 minutos
            await _userManager.AccessFailedAsync(usuario);
            return Unauthorized(credencialesInvalidas);
        }

        // Contraseña correcta, pero la cuenta puede estar deshabilitada
        if (!usuario.Habilitado)
        {
            return StatusCode(403, new { mensaje = "La cuenta no está habilitada." });
        }

        // Login correcto: reiniciamos el contador de fallos
        await _userManager.ResetAccessFailedCountAsync(usuario);

        var roles = await _userManager.GetRolesAsync(usuario);
        var (token, expira) = _tokenService.GenerarToken(usuario, roles);

        return Ok(new LoginResponse
        {
            Token = token,
            ExpiraEnUtc = expira,
            Roles = roles.ToList()
        });
    }
}