using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TIENDA_TEST_ADRI.Data;
using TIENDA_TEST_ADRI.Models;

namespace TIENDA_TEST_ADRI.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthApiController : ControllerBase
    {
        private readonly TiendaDbContext _context;

        public AuthApiController(TiendaDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// POST /api/AuthApi/login
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginApiRequest request)
        {
            if (string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                return BadRequest(new { success = false, message = "Email y contraseña son obligatorios." });

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (usuario == null || !BCryptHelper.VerifyPassword(request.Password, usuario.Password))
                return Unauthorized(new { success = false, message = "Email o contraseña incorrectos." });

            return Ok(new
            {
                success = true,
                message = "Login exitoso.",
                usuario = new
                {
                    usuario.Id,
                    usuario.Nombre,
                    usuario.Email,
                    usuario.Rol
                }
            });
        }

        /// <summary>
        /// POST /api/AuthApi/registro
        /// </summary>
        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] RegistroApiRequest request)
        {
            if (string.IsNullOrEmpty(request.Nombre) || string.IsNullOrEmpty(request.Email) || string.IsNullOrEmpty(request.Password))
                return BadRequest(new { success = false, message = "Todos los campos son obligatorios." });

            if (request.Password.Length < 6)
                return BadRequest(new { success = false, message = "La contraseña debe tener al menos 6 caracteres." });

            if (await _context.Usuarios.AnyAsync(u => u.Email == request.Email))
                return Conflict(new { success = false, message = "Ya existe un usuario con ese email." });

            var usuario = new Usuario
            {
                Nombre = request.Nombre,
                Email = request.Email,
                Password = BCryptHelper.HashPassword(request.Password),
                Rol = "Usuario"
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Created("", new
            {
                success = true,
                message = "Usuario registrado exitosamente.",
                usuario = new { usuario.Id, usuario.Nombre, usuario.Email, usuario.Rol }
            });
        }
    }

    public class LoginApiRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class RegistroApiRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
