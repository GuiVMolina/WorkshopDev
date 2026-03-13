using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WorkshopDev.Applications.Services;
using WorkshopDev.DTOs.EventoDto;
using WorkshopDev.DTOs.UsuarioDto;
using WorkshopDev.Exceptions;

namespace WorkshopDev.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventoController : ControllerBase
    {
        private readonly EventoService _service;

        public EventoController(EventoService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<LerEventoDto>> Listar()
        {
            List<LerEventoDto> eventos = _service.Listar();

            return Ok(eventos);
        }

        [HttpGet("{id}")]
        public ActionResult<LerEventoDto> ObterPorId(int id)
        {
            LerEventoDto evento = _service.ObterPorId(id);

            if (evento == null)
            {
                return NotFound();
            }

            return Ok(evento);
        }

        [HttpPost]
        [Authorize]
        public ActionResult<LerEventoDto> Adicionar(CriarEventoDto eventoDto, int usuarioId)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            try
            {
                LerEventoDto eventoCriado = _service.Adicionar(eventoDto, usuarioId);

                return StatusCode(201, eventoCriado);
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public ActionResult<LerEventoDto> Atualizar(int id, AtualizarEventoDto eventoDto, int usuarioId)
        {
            try
            {
                LerEventoDto eventoAtualizado = _service.Atualizar(id, eventoDto, usuarioId);

                return StatusCode(200, eventoAtualizado);
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public ActionResult Remover(int id, int usuarioId)
        {
            try
            {
                _service.Remover(id, usuarioId);
                return StatusCode(204);
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
