namespace WorkshopDev.DTOs.InscricaoDto
{
    public class LerInscricaoDto
    {
        // Usuários
        public List<int> UsuarioIds { get; set; } = new();
        public List<string> Usuarios { get; set; } = new();

        // Eventos
        public List<int> EventoIds { get; set; } = new();
        public List<string> Eventos { get; set; } = new();
    }
}
