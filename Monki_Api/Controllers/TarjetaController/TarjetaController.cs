using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Monki_Api.Data;
using Monki_Api.Dto;
using Monki_Api.Dto.Tarjeta;
using Monki_Api.Enums;
using Monki_Api.Models;
using Monki_Api.Service;

namespace Monki_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TarjetaController : ControllerBase
    {
        private readonly MonkiContext _context;
        private readonly SpacedRepetitionService _spacedRepetition;

        public TarjetaController(MonkiContext context, SpacedRepetitionService spacedRepetition)
        {
            _context = context;
            _spacedRepetition = spacedRepetition;
        }

        [HttpGet("obtenerPorMazo/{mazoId}")]
        public async Task<ActionResult> GetTarjetaByMazo(
            [FromRoute] int mazoId,
            [FromQuery] int page = 1,
            [FromQuery] int size = 10)
        {
            try
            {
                var total = await _context.Tarjetas.CountAsync(t => t.mazoId == mazoId);
                var tarjetas = await _context.Tarjetas
                    .Where(t => t.mazoId == mazoId)
                    .Skip((page - 1) * size)
                    .Take(size)
                    .ToListAsync();

                if (!tarjetas.Any())
                    return NotFound(new ResponseDto<List<TarjetaModel>>
                    {
                        funciono = false,
                        mensaje = Mensajes.TarjetasNoEncontradas.getMensaje(),
                        objeto = null
                    });

                return Ok(new ResponseDto<List<TarjetaModel>>
                {
                    funciono = true,
                    mensaje = $"{total} tarjetas encontradas, página {page}",
                    objeto = tarjetas
                });
            }
            catch (Exception e)
            {
                return BadRequest(new ResponseDto<List<TarjetaModel>>
                {
                    funciono = false,
                    mensaje = Mensajes.Error.getMensaje() + e.Message,
                    objeto = null
                });
            }
        }

        [HttpGet("obtenerPorId/{id}")]
        public async Task<ActionResult> GetTarjetaById([FromRoute] int id)
        {
            try
            {
                var tarjeta = await _context.Tarjetas.FirstOrDefaultAsync(t => t.Id == id);
                if (tarjeta == null)
                    return NotFound(new ResponseDto<TarjetaModel>
                    {
                        funciono = false,
                        mensaje = Mensajes.TarjetaNoEncontrada.getMensaje(),
                        objeto = null
                    });

                return Ok(new ResponseDto<TarjetaModel>
                {
                    funciono = true,
                    mensaje = Mensajes.TarjetaObtenida.getMensaje(),
                    objeto = tarjeta
                });
            }
            catch (Exception e)
            {
                return BadRequest(new ResponseDto<TarjetaModel>
                {
                    funciono = false,
                    mensaje = Mensajes.Error.getMensaje() + e.Message,
                    objeto = null
                });
            }
        }

        [HttpPost("crear")]
        public async Task<ActionResult> CreateTarjeta([FromBody] CrearTarjetaDto dto)
        {
            try
            {
                var tarjeta = new TarjetaModel
                {
                    mazoId = dto.MazoId,
                    frente = dto.Frente,
                    reverso = dto.Reverso,
                    foto = dto.Foto
                };
                _context.Tarjetas.Add(tarjeta);
                await _context.SaveChangesAsync();

                return Ok(new ResponseDto<TarjetaModel>
                {
                    funciono = true,
                    mensaje = Mensajes.TarjetaCreada.getMensaje(),
                    objeto = tarjeta
                });
            }
            catch (Exception e)
            {
                return BadRequest(new ResponseDto<TarjetaModel>
                {
                    funciono = false,
                    mensaje = Mensajes.Error.getMensaje() + e.Message,
                    objeto = null
                });
            }
        }

        [HttpPut("editar/{id}")]
        public async Task<ActionResult> EditTarjeta([FromRoute] int id, [FromBody] EditarTarjetaDto dto)
        {
            try
            {
                var userId = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new ResponseDto<TarjetaModel>
                    {
                        funciono = false,
                        mensaje = Mensajes.UsuarioNoEncontrado.getMensaje(),
                        objeto = null
                    });

                var tarjetaExistente = await _context.Tarjetas
                    .Include(t => t.Mazo)
                    .FirstOrDefaultAsync(t => t.Id == id && t.Mazo.usuario == userId);

                if (tarjetaExistente == null)
                    return NotFound(new ResponseDto<TarjetaModel>
                    {
                        funciono = false,
                        mensaje = Mensajes.TarjetaNoEncontrada.getMensaje(),
                        objeto = null
                    });

                tarjetaExistente.frente = dto.frente;
                tarjetaExistente.reverso = dto.reverso;
                tarjetaExistente.foto = dto.foto;
                await _context.SaveChangesAsync();

                return Ok(new ResponseDto<TarjetaModel>
                {
                    funciono = true,
                    mensaje = Mensajes.TarjetaObtenida.getMensaje(),
                    objeto = tarjetaExistente
                });
            }
            catch (Exception e)
            {
                return BadRequest(new ResponseDto<TarjetaModel>
                {
                    funciono = false,
                    mensaje = Mensajes.Error.getMensaje() + e.Message,
                    objeto = null
                });
            }
        }

        [HttpDelete("eliminar/{id}")]
        public async Task<ActionResult> DeleteTarjeta([FromRoute] int id)
        {
            try
            {
                var userId = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new ResponseDto<TarjetaModel>
                    {
                        funciono = false,
                        mensaje = Mensajes.UsuarioNoEncontrado.getMensaje(),
                        objeto = null
                    });

                var tarjetaExistente = await _context.Tarjetas
                    .Include(t => t.Mazo)
                    .FirstOrDefaultAsync(t => t.Id == id && t.Mazo.usuario == userId);

                if (tarjetaExistente == null)
                    return NotFound(new ResponseDto<TarjetaModel>
                    {
                        funciono = false,
                        mensaje = Mensajes.TarjetaNoEncontrada.getMensaje(),
                        objeto = null
                    });

                _context.Tarjetas.Remove(tarjetaExistente);
                await _context.SaveChangesAsync();

                return Ok(new ResponseDto<TarjetaModel>
                {
                    funciono = true,
                    mensaje = Mensajes.TarjetaEliminada.getMensaje(),
                    objeto = tarjetaExistente
                });
            }
            catch (Exception e)
            {
                return BadRequest(new ResponseDto<TarjetaModel>
                {
                    funciono = false,
                    mensaje = Mensajes.Error.getMensaje() + e.Message,
                    objeto = null
                });
            }
        }

        [HttpPut("revisar/{id}")]
        public async Task<ActionResult> RevisarTarjeta([FromRoute] int id, [FromBody] RevisarTarjetaDto dto)
        {
            try
            {
                var userId = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new ResponseDto<TarjetaModel>
                    {
                        funciono = false,
                        mensaje = Mensajes.UsuarioNoEncontrado.getMensaje(),
                        objeto = null
                    });

                var tarjeta = await _context.Tarjetas
                    .Include(t => t.Mazo)
                    .FirstOrDefaultAsync(t => t.Id == id && t.Mazo.usuario == userId);

                if (tarjeta == null)
                    return NotFound(new ResponseDto<TarjetaModel>
                    {
                        funciono = false,
                        mensaje = Mensajes.TarjetaNoEncontrada.getMensaje(),
                        objeto = null
                    });

                tarjeta = _spacedRepetition.Revisar(tarjeta, dto.Calificacion);
                await _context.SaveChangesAsync();

                return Ok(new ResponseDto<TarjetaModel>
                {
                    funciono = true,
                    mensaje = "Tarjeta revisada correctamente",
                    objeto = tarjeta
                });
            }
            catch (Exception e)
            {
                return BadRequest(new ResponseDto<TarjetaModel>
                {
                    funciono = false,
                    mensaje = Mensajes.Error.getMensaje() + e.Message,
                    objeto = null
                });
            }
        }

        [HttpGet("pendientes/{mazoId}")]
        public async Task<ActionResult> GetPendientes([FromRoute] int mazoId)
        {
            try
            {
                var userId = User.FindFirst("userId")?.Value;
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized(new ResponseDto<List<TarjetaModel>>
                    {
                        funciono = false,
                        mensaje = Mensajes.UsuarioNoEncontrado.getMensaje(),
                        objeto = null
                    });

                var tarjetas = await _context.Tarjetas
                    .Include(t => t.Mazo)
                    .Where(t => t.mazoId == mazoId
                             && t.Mazo.usuario == userId
                             && t.ProximaRevision <= DateTime.UtcNow)
                    .ToListAsync();

                return Ok(new ResponseDto<List<TarjetaModel>>
                {
                    funciono = true,
                    mensaje = $"{tarjetas.Count} tarjetas pendientes hoy",
                    objeto = tarjetas
                });
            }
            catch (Exception e)
            {
                return BadRequest(new ResponseDto<List<TarjetaModel>>
                {
                    funciono = false,
                    mensaje = Mensajes.Error.getMensaje() + e.Message,
                    objeto = null
                });
            }
        }
    }
}