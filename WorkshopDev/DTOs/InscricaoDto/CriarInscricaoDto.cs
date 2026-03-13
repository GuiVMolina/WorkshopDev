namespace WorkshopDev.DTOs.InscricaoDto
{
    public class CriarInscricaoDto
    {
        public List<int> UsuarioIds { get; set; } = new();

        public List<int> EventoIds { get; set; } = new();
    }
}
