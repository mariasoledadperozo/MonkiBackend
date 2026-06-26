using System.IdentityModel.Tokens.Jwt;  
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Monki_Api.Data;
using Monki_Api.Dto;
using Monki_Api.Dto.Usuario;
using Monki_Api.Enums;
using Monki_Api.Models;

namespace Monki_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private IConfiguration _config;
        private MonkiContext _context;

        public AuthController(IConfiguration config, MonkiContext context)
        {
            _config = config;
            _context = context; 
        }

        [HttpPost("crearSesion")]
        public async Task<IActionResult> CrearCuenta(CrearCuentaDto dto)
        {
            try {
                var userId = Guid.NewGuid().ToString();
                UsuarioModel usuario = new UsuarioModel(
                        nombre: dto.nombre,
                        apellidos: dto.apellidos,
                        sexo: dto?.sexo,
                        id: userId,
                        estudios: dto?.estudios
                    );

                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();
                var token = generarToken(userId);
                return Ok(new ResponseDto<string>
                {
                    funciono = true,
                    mensaje = Mensajes.SesionCreada.getMensaje(),
                    objeto = token
                });
            }
            catch (Exception e) { 
                return BadRequest(new ResponseDto<string>
                {
                    funciono = false,
                    mensaje = Mensajes.Error.getMensaje() + e.Message,
                    objeto = e.Message
                });
            }
        }
        [Authorize]
        [HttpDelete("eliminarSesion")]
        public async Task<IActionResult> EliminarSesion()
        {
            try {
                var userId = User.FindFirst("userId")?.Value;
                var usuario = await _context.Usuarios.FindAsync(userId);
                if (usuario == null)
                {
                    return NotFound(new ResponseDto<string>
                    {
                        funciono = false,
                        mensaje = Mensajes.UsuarioNoEncontrado.getMensaje(),
                        objeto = null
                    });
                }
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
                return Ok(new ResponseDto<string>
                {
                    funciono = true,
                    mensaje = Mensajes.SesionCerrada.getMensaje(),
                    objeto = null
                });
            }
            catch (Exception e) { 
                return BadRequest(new ResponseDto<string>
                {
                    funciono = false,
                    mensaje = Mensajes.Error.getMensaje() + e.Message,
                    objeto = e.Message
                });
            }
        }



        private String generarToken(String userId)
        {
            var claims = new[]
            {
                new Claim("userId", userId),
                new Claim("role", "guest")
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.GetSection("JWT:Key").Value));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var securityToken = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddYears(50),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(securityToken);

        }
    }


}
