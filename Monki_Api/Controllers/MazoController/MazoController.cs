using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Monki_Api.Data;
using Monki_Api.Dto;
using Monki_Api.Dto.Mazo;
using Monki_Api.Enums;
using Monki_Api.Models;
using Monki_Api.Service;

namespace Monki_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MazoController : ControllerBase
    {
        private readonly MonkiContext _context;
        private readonly MazoService _service;

        public MazoController(MonkiContext context, MazoService service)
        {
            _context = context;
            _service = service;
        }

        [HttpPost("crear")]
        public async Task<ActionResult> Create([FromBody] CrearMazoDto mazo)
        {
            try
            {
                var userId = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new ResponseDto<MazoModel>
                    {
                        funciono = false,
                        mensaje = Mensajes.UsuarioNoEncontrado.getMensaje(),
                        objeto = null
                    });

                var createMazoModel = new MazoModel
                {
                    nombre = mazo.nombre,
                    descripcion = mazo.descripcion,
                    fechaExaminacion = mazo.fechaExaminacion,
                    usuario = userId
                };

                _context.Mazos.Add(createMazoModel);
                await _context.SaveChangesAsync();

                return Ok(new ResponseDto<MazoModel>
                {
                    funciono = true,
                    mensaje = Mensajes.MazoCreado.getMensaje(),
                    objeto = createMazoModel
                });
            }
            catch (Exception e)
            {
                return BadRequest(new ResponseDto<MazoModel>
                {
                    funciono = false,
                    mensaje = Mensajes.Error.getMensaje() + e.Message,
                    objeto = null
                });
            }
        }

        [HttpPut("editar/{id}")]
        public async Task<ActionResult> Edit(int id, [FromBody] EditarMazoDto dto)
        {
            try
            {
                var userId = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new ResponseDto<MazoModel>
                    {
                        funciono = false,
                        mensaje = Mensajes.UsuarioNoEncontrado.getMensaje(),
                        objeto = null
                    });

                var mazo = _context.Mazos.FirstOrDefault(m => m.Id == id && m.usuario == userId);
                if (mazo == null)
                    return NotFound(new ResponseDto<MazoModel>
                    {
                        funciono = false,
                        mensaje = Mensajes.MazoNoEncontrado.getMensaje(),
                        objeto = null
                    });

                mazo.nombre = dto.Nombre;
                mazo.descripcion = dto.Descripcion;
                mazo.fechaExaminacion = dto.FechaExaminacion;
                await _context.SaveChangesAsync();

                return Ok(new ResponseDto<MazoModel>
                {
                    funciono = true,
                    mensaje = Mensajes.MazoEncontrado.getMensaje(),
                    objeto = mazo
                });
            }
            catch (Exception e)
            {
                return BadRequest(new ResponseDto<MazoModel>
                {
                    funciono = false,
                    mensaje = Mensajes.Error.getMensaje() + e.Message,
                    objeto = null
                });
            }
        }

        [HttpDelete("eliminar/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var userId = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new ResponseDto<MazoModel>
                    {
                        funciono = false,
                        mensaje = Mensajes.UsuarioNoEncontrado.getMensaje(),
                        objeto = null
                    });

                var mazo = _context.Mazos.FirstOrDefault(m => m.Id == id && m.usuario == userId);
                if (mazo == null)
                    return NotFound(new ResponseDto<MazoModel>
                    {
                        funciono = false,
                        mensaje = Mensajes.MazoNoEncontrado.getMensaje(),
                        objeto = null
                    });

                _context.Mazos.Remove(mazo);
                await _context.SaveChangesAsync();

                return Ok(new ResponseDto<MazoModel>
                {
                    funciono = true,
                    mensaje = Mensajes.MazoEliminado.getMensaje(),
                    objeto = null
                });
            }
            catch (Exception e)
            {
                return BadRequest(new ResponseDto<MazoModel>
                {
                    funciono = false,
                    mensaje = Mensajes.Error.getMensaje() + e.Message,
                    objeto = null
                });
            }
        }

        [HttpGet("obtener")]
        public async Task<ActionResult> GetByUser(
            [FromQuery] int page = 1,
            [FromQuery] int size = 10)
        {
            try
            {
                var userId = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new ResponseDto<List<MazoModel>>
                    {
                        funciono = false,
                        mensaje = Mensajes.UsuarioNoEncontrado.getMensaje(),
                        objeto = null
                    });

                var total = await _context.Mazos.CountAsync(m => m.usuario == userId);
                var mazos = await _context.Mazos
                    .Where(m => m.usuario == userId)
                    .Skip((page - 1) * size)
                    .Take(size)
                    .ToListAsync();

                if (!mazos.Any())
                    return NotFound(new ResponseDto<List<MazoModel>>
                    {
                        funciono = false,
                        mensaje = Mensajes.MazoVacio.getMensaje(),
                        objeto = null
                    });

                return Ok(new ResponseDto<List<MazoModel>>
                {
                    funciono = true,
                    mensaje = $"{total} mazos encontrados, página {page}",
                    objeto = mazos
                });
            }
            catch (Exception e)
            {
                return BadRequest(new ResponseDto<List<MazoModel>>
                {
                    funciono = false,
                    mensaje = Mensajes.Error.getMensaje() + e.Message,
                    objeto = null
                });
            }
        }

        [HttpPost("agregarMazoDefecto/{id}")]
        public async Task<ActionResult> AgregarMazoDefecto(int id)
        {
            string? mazoElegido = id switch
            {
                1 => "BOE",
                2 => "PermisoB",
                3 => "InglesPAU",
                4 => "ProgDAM1",
                _ => null
            };

            if (mazoElegido == null)
                return BadRequest(new ResponseDto<MazoModel>
                {
                    funciono = false,
                    mensaje = Mensajes.MazoNoEncontrado.getMensaje(),
                    objeto = null
                });

            try
            {
                var userId = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new ResponseDto<MazoModel>
                    {
                        funciono = false,
                        mensaje = Mensajes.UsuarioNoEncontrado.getMensaje(),
                        objeto = null
                    });

                var resultado = await _service.AddMazoByDefault(userId, mazoElegido);
                if (!resultado.funciono)
                    return BadRequest(resultado);

                return Ok(resultado);
            }
            catch (Exception e)
            {
                return BadRequest(new ResponseDto<MazoModel>
                {
                    funciono = false,
                    mensaje = Mensajes.Error.getMensaje() + e.Message,
                    objeto = null
                });
            }
        }
    }
}