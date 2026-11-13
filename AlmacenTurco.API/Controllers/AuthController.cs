
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using AlmacenTurco.API.DTOs;
using AlmacenTurco.Data.Data;

namespace AlmacenTurco.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AlmacenTurcoContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(
            AlmacenTurcoContext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            // 1. Buscar y validar el usuario
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.Usuario1 == dto.Usuario &&
                    u.Clave == dto.Clave);

            if (usuario == null)
                return Unauthorized("Usuario o contraseña incorrectos.");

            // 2. Obtener configuración JWT
            var jwtKey = _configuration["Jwt:Key"]!;
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            // 3. Crear información del usuario
            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    usuario.IdUsuario.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    usuario.Usuario1),

                new Claim(
                    ClaimTypes.Role,
                    usuario.Rol)
            };

            // 4. Crear el token
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = issuer,
                Audience = audience,
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(60),
                SigningCredentials = credentials
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.CreateToken(tokenDescriptor);

            var tokenGenerado = tokenHandler.WriteToken(token);

            // 5. Devolver respuesta
            return Ok(new
            {
                Mensaje = "Inicio de sesión exitoso.",
                Usuario = usuario.Usuario1,
                Rol = usuario.Rol,
                Token = tokenGenerado
            });
        }
    }
}
