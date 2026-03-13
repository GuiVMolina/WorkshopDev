using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WorkshopDev.Applications.Services;
using WorkshopDev.DTOs.InscricaoDto;
using WorkshopDev.Exceptions;

namespace WorkshopDev.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InscricaoController : ControllerBase
    {
        private readonly InscricaoService _service;

        public InscricaoController(InscricaoService service)
        {
            _service = service;
        }

        [HttpGet]
        public ActionResult<List<LerInscricaoDto>> Listar()
        {
            List<LerInscricaoDto> inscricaos = _service.Listar();

            return Ok(inscricaos);
        }

        [HttpGet("{id}")]
        public ActionResult<LerInscricaoDto> ObterPorId(int id)
        {
            LerInscricaoDto inscricao = _service.ObterPorId(id);

            if (inscricao == null)
            {
                return NotFound();
            }

            return Ok(inscricao);
        }

        [HttpPost]
        [Authorize]
        public ActionResult<LerInscricaoDto> Adicionar(CriarInscricaoDto inscricaoDto, int usuarioId, int eventoId)
        {
            try
            {
                LerInscricaoDto inscricaoCriado = _service.Adicionar(inscricaoDto, usuarioId, eventoId);

                return StatusCode(201, inscricaoCriado);
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [Authorize]
        public ActionResult<LerInscricaoDto> Atualizar(int id, AtualizarInscricaoDto inscricaoDto)
        {
            try
            {
                LerInscricaoDto inscricaoAtualizada = _service.Atualizar(id, inscricaoDto);

                return StatusCode(200, inscricaoAtualizada);
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public ActionResult Remover(int id)
        {
            try
            {
                _service.Remover(id);
                return StatusCode(204);
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
