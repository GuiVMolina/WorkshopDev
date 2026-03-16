using WorkshopDev.Domains;
using WorkshopDev.DTOs.UsuarioDto;
using WorkshopDev.Exceptions;

namespace WorkshopDev.Applications.Regras
{
    public class ValidacaoUsuario
    {
        // Valida se o Usuário existe
        public static void ValidarExiste(Usuario? usuario)
        {
            if (usuario == null)
            {
                throw new DomainException("Usuário não encontrado.");
            }
        }

        // Valida se o Usuário tem permissão
        public static void ValidarTipoUsuario(LerUsuarioDto tipoUsuario)
        {
            if (string.Equals(tipoUsuario.TipoUsuario, "Participante", StringComparison.OrdinalIgnoreCase))
            {
                throw new DomainException("Usuário comum não pode realizar essa ação.");
            }
        }
    }
}