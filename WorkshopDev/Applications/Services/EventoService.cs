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
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EventoService(IEventoRepository repository, IUsuarioRepository usuarioRepository, IHttpContextAccessor httpContextAccessor)
        {
            _repository = repository;
            _usuarioRepository = usuarioRepository;
            _httpContextAccessor = httpContextAccessor;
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

        private void ValidarPermissaoAdmin()
        {
            // Pega o 'Role' que adicionamos no Token (ClaimTypes.Role)
            var tipoUsuario = _httpContextAccessor.HttpContext?.User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;

            // Usa sua classe de validação
            ValidacaoUsuario.ValidarTipoUsuario(new LerUsuarioDto { TipoUsuario = tipoUsuario });
        }

        public List<LerEventoDto> Listar()
        {
            List<Evento> eventos = _repository.Listar();

            List<LerEventoDto> eventoDto = eventos
                .Select(eventoBanco => LerDto(eventoBanco))
                .ToList();
            return eventoDto;
        }

        // Repare que removi o "int usuarioId" dos parâmetros
        public LerEventoDto Adicionar(CriarEventoDto eventoDto)
        {
            ValidarPermissaoAdmin();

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

        public LerEventoDto Atualizar(int id, AtualizarEventoDto eventoDto)
        {
            ValidarPermissaoAdmin();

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

        public void Remover(int id)
        {
            ValidarPermissaoAdmin();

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
