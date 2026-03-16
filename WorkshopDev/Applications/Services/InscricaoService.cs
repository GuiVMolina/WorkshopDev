using Microsoft.AspNetCore.Http;
using WorkshopDev.Applications.Conversoes;
using WorkshopDev.Applications.Regras;
using WorkshopDev.Domains;
using WorkshopDev.DTOs.InscricaoDto;
using WorkshopDev.DTOs.UsuarioDto;
using WorkshopDev.Exceptions;
using WorkshopDev.Interfaces;

namespace WorkshopDev.Applications.Services
{
    public class InscricaoService
    {
        private readonly IInscricaoRepository _repository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public InscricaoService(IInscricaoRepository repository, IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _httpContextAccessor = httpContextAccessor;
        }

        private void ValidarPermissaoAdmin()
        {
            // Pega o 'Role' que adicionamos no Token (ClaimTypes.Role)
            var tipoUsuario = _httpContextAccessor.HttpContext?.User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            // Usa sua classe de validação
            ValidacaoUsuario.ValidarTipoUsuario(new LerUsuarioDto { TipoUsuario = tipoUsuario });
        }

        public List<LerInscricaoDto> Listar()
        {
            List<Inscricao> inscricaos = _repository.Listar();

            List<LerInscricaoDto> inscricaoDto = inscricaos
                .Select(i => InscricaoParaDto.ConverterParaDto(i))
                .ToList();

            return inscricaoDto;
        }

        public LerInscricaoDto Adicionar(CriarInscricaoDto inscricaoDto, int usuarioId, int eventoId)
        {
            ValidarPermissaoAdmin();

            Inscricao inscricao = new Inscricao
            {
                UsuarioID = usuarioId,
                EventoID = eventoId
            };

            _repository.Adicionar(inscricao,
                inscricaoDto.UsuarioIds,
                inscricaoDto.EventoIds);

            return InscricaoParaDto.ConverterParaDto(inscricao);
        }

        public LerInscricaoDto Atualizar(int id, AtualizarInscricaoDto inscricaoDto)
        {
            ValidarPermissaoAdmin();

            Inscricao inscricaoBanco = _repository.ObterPorId(id);

            if (inscricaoBanco == null)
            {
                throw new DomainException("Inscrição não encontrada.");
            }

            _repository.Atualizar(inscricaoBanco,
                inscricaoDto.UsuarioIds,
                inscricaoDto.EventoIds);

            return InscricaoParaDto.ConverterParaDto(inscricaoBanco);
        }

        public void Remover(int id)
        {
            ValidarPermissaoAdmin();

            Inscricao inscricao = _repository.ObterPorId(id);

            if (inscricao == null)
            {
                throw new DomainException("Inscrição não encontrado.");
            }

            _repository.Remover(id);
        }
        public LerInscricaoDto ObterPorId(int id)
        {
            Inscricao? inscricao = _repository.ObterPorId(id);

            if (inscricao == null)
            {
                throw new Exception("Inscrição não existe.");
            }

            return InscricaoParaDto.ConverterParaDto(inscricao);
        }
    }
}
