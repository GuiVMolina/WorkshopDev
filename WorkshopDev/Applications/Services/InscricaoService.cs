using WorkshopDev.Applications.Conversoes;
using WorkshopDev.Domains;
using WorkshopDev.DTOs.InscricaoDto;
using WorkshopDev.Exceptions;
using WorkshopDev.Interfaces;

namespace WorkshopDev.Applications.Services
{
    public class InscricaoService
    {
        private readonly IInscricaoRepository _repository;

        public InscricaoService(IInscricaoRepository repository)
        {
            _repository = repository;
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
