namespace WorkshopDev.DTOs.InscricaoDto
{
    public class AtualizarInscricaoDto
    {
        public List<int> UsuarioIds { get; set; } = new();

        public List<int> EventoIds { get; set; } = new();
    }
}
