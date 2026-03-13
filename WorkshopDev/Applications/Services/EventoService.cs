using System.Security.Cryptography;
using System.Text;
using WorkshopDev.Applications.Regras;
using WorkshopDev.Domains;
using WorkshopDev.DTOs.EventoDto;
using WorkshopDev.DTOs.UsuarioDto;
using WorkshopDev.Exceptions;
using WorkshopDev.Interfaces;

namespace WorkshopDev.Applications.Services
{
    public class EventoService
    {
        private readonly IEventoRepository _repository;
        private readonly IUsuarioRepository _usuarioRepository;

        public EventoService(IEventoRepository repository, IUsuarioRepository usuarioRepository)
        {
            _repository = repository;
            _usuarioRepository = usuarioRepository;
        }

        private static LerEventoDto LerDto(Evento evento)
        {
            LerEventoDto lerEvento = new LerEventoDto
            {
                EventoID = evento.EventoID,
                Nome = evento.Nome,
                LocalEvento = evento.LocalEvento,
                DataEvento = evento.DataEvento,
                StatusEvento = evento.StatusEvento
            };

            return lerEvento;
        }

        public List<LerEventoDto> Listar()
        {
            List<Evento> eventos = _repository.Listar();

            List<LerEventoDto> eventoDto = eventos
                .Select(eventoBanco => LerDto(eventoBanco))
                .ToList();
            return eventoDto;
        }

        public LerEventoDto Adicionar(CriarEventoDto eventoDto, int usuarioId)
        {
            var usuario = _usuarioRepository.ObterPorId(usuarioId);
            ValidacaoUsuario.ValidarExiste(usuario);
            var usuarioDto = new LerUsuarioDto{TipoUsuario = usuario.TipoUsuario};
            ValidacaoUsuario.ValidarTipoUsuario(usuarioDto);

            Evento evento = new Evento
            {
                Nome = eventoDto.Nome,
                LocalEvento = eventoDto.LocalEvento,
                DataEvento = eventoDto.DataEvento,
                StatusEvento = true
            };

            _repository.Adicionar(evento);

            return LerDto(evento);
        }

        public LerEventoDto Atualizar(int id, AtualizarEventoDto eventoDto, int usuarioId)
        {
            var usuario = _usuarioRepository.ObterPorId(usuarioId);
            ValidacaoUsuario.ValidarExiste(usuario);
            ValidacaoUsuario.ValidarTipoUsuario(new LerUsuarioDto { TipoUsuario = usuario.TipoUsuario });

            Evento eventoBanco = _repository.ObterPorId(id);
            if (eventoBanco == null) throw new DomainException("Evento não encontrado.");

            eventoBanco.Nome = eventoDto.Nome;
            eventoBanco.LocalEvento = eventoDto.LocalEvento;
            eventoBanco.DataEvento = eventoDto.DataEvento;

            if (eventoDto.statusEvento.HasValue)
                eventoBanco.StatusEvento = eventoDto.statusEvento.Value;

            _repository.Atualizar(eventoBanco);
            return LerDto(eventoBanco);
        }

        public void Remover(int id, int usuarioId)
        {
            var usuario = _usuarioRepository.ObterPorId(usuarioId);
            ValidacaoUsuario.ValidarExiste(usuario);
            ValidacaoUsuario.ValidarTipoUsuario(new LerUsuarioDto { TipoUsuario = usuario.TipoUsuario });

            Evento evento = _repository.ObterPorId(id);
            if (evento == null) throw new DomainException("Evento não encontrado.");

            _repository.Remover(id);
        }
        public LerEventoDto ObterPorId(int id)
        {
            Evento? evento = _repository.ObterPorId(id);

            if (evento == null)
            {
                throw new Exception("Evento não existe.");
            }

            return LerDto(evento);
        }
    }
}
