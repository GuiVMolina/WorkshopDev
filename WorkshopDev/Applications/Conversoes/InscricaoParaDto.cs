using WorkshopDev.Domains;
using WorkshopDev.DTOs.InscricaoDto;

namespace WorkshopDev.Applications.Conversoes
{
    public class InscricaoParaDto
    {
        public static LerInscricaoDto ConverterParaDto(Inscricao inscricao) => new LerInscricaoDto
        {
            InscricaoID = inscricao.InscricaoID,

            UsuarioIds = inscricao.Usuario != null
                ? new List<int> { inscricao.Usuario.UsuarioID }
                : new List<int>(),

            Usuarios = inscricao.Usuario != null
                ? new List<string> { inscricao.Usuario.Nome }
                : new List<string>(),

            EventoIds = inscricao.Evento != null
                ? new List<int> { inscricao.Evento.EventoID }
                : new List<int>(),

            Eventos = inscricao.Evento != null
                ? new List<string> { inscricao.Evento.Nome }
                : new List<string>()
        };
    }
}