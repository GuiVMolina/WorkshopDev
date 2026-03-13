using WorkshopDev.Domains;

namespace WorkshopDev.Interfaces
{
    public interface IInscricaoRepository
    {
        List<Inscricao> Listar();
        Inscricao ObterPorId(int id);
        void Adicionar(Inscricao inscricao, List<int> UsuarioIds, List<int> EventoIds);
        void Atualizar(Inscricao inscricao, List<int> UsuarioIds, List<int> EventoIds);
        void Remover(int id);
    }
}
