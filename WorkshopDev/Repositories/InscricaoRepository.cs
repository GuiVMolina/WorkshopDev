using Microsoft.EntityFrameworkCore;
using WorkshopDev.Contexts;
using WorkshopDev.Domains;
using WorkshopDev.Interfaces;

namespace WorkshopDev.Repositories
{
    public class InscricaoRepository : IInscricaoRepository
    {
        private readonly WorkshopDBContext _context;
        public InscricaoRepository(WorkshopDBContext context)
        {
            _context = context;
        }

        public List<Inscricao> Listar()
        {
            return _context.Inscricao
                .Include(i => i.Usuario)
                .Include(i => i.Evento)
                .ToList();
        }

        public Inscricao? ObterPorId(int id)
        {
            return _context.Inscricao.Find(id);
        }

        public void Adicionar(Inscricao inscricao, List<int> InscricaoIds, List<int> EventoIds)
        {
            _context.Inscricao.Add(inscricao);
            _context.SaveChanges();
        }

        public void Atualizar(Inscricao inscricao, List<int> InscricaoIds, List<int> EventoIds)
        {
            Inscricao? inscricaoBanco = _context.Inscricao.FirstOrDefault(inscricaoAux => inscricaoAux.InscricaoID == inscricao.InscricaoID);
            if (inscricaoBanco == null)
            {
                return;
            }

            inscricaoBanco.InscricaoID = inscricao.InscricaoID;
            inscricaoBanco.EventoID = inscricao.EventoID;

            _context.SaveChanges();
        }

        public void Remover(int id)
        {
            Inscricao? inscricao = _context.Inscricao.FirstOrDefault(inscricaoAux => inscricaoAux.InscricaoID == id);

            _context.Inscricao.Remove(inscricao);
            _context.SaveChanges();
        }
    }
}
