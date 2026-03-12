using WorkshopDev.Exceptions;

namespace WorkshopDev.Applications.Regras
{
    public class ValidarDataExpiracao
    {
        public static void ValidarDataExpericao(DateTime dataExpiracao)
        {
            if (dataExpiracao <= DateTime.Now)
            {
                throw new DomainException("Data de expiração deve ser futura.");
            }
        }
    }
}
