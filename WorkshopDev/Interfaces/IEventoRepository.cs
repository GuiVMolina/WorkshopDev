using WorkshopDev.Domains;

namespace WorkshopDev.Interfaces
{
    public interface IEventoRepository
    {
        List<Evento> Listar();
        Evento ObterPorId(int id);
        void Adicionar(Evento evento);
        void Atualizar(Evento evento);
        void Remover(int id);
    }
}
