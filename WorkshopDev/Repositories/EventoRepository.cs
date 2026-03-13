using WorkshopDev.Contexts;
using WorkshopDev.Domains;
using WorkshopDev.Interfaces;

namespace WorkshopDev.Repositories
{
    public class EventoRepository : IEventoRepository
    {
        private readonly WorkshopDBContext _context;
        public EventoRepository(WorkshopDBContext context)
        {
            _context = context;
        }

        public List<Evento> Listar()
        {
            return _context.Evento.ToList();
        }

        public Evento? ObterPorId(int id)
        {
            return _context.Evento.Find(id);
        }

        public void Adicionar(Evento evento)
        {
            _context.Evento.Add(evento);
            _context.SaveChanges();
        }

        public void Atualizar(Evento evento)
        {
            Evento? eventoBanco = _context.Evento.FirstOrDefault(eventoAux => eventoAux.EventoID == evento.EventoID);
            if (eventoBanco == null)
            {
                return;
            }

            eventoBanco.Nome = evento.Nome;
            eventoBanco.LocalEvento = evento.LocalEvento;
            eventoBanco.DataEvento = evento.DataEvento;

            _context.SaveChanges();
        }

        public void Remover(int id)
        {
            Evento? evento = _context.Evento.FirstOrDefault(eventoAux => eventoAux.EventoID == id);

            _context.Evento.Remove(evento);
            _context.SaveChanges();
        }
    }
}
