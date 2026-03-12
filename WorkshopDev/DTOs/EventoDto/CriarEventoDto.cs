namespace WorkshopDev.DTOs.EventoDto
{
    public class CriarEventoDto
    {
        public string Nome { get; set; } = null!;

        public string LocalEvento { get; set; } = null!;

        public DateTime DataEvento { get; set; }
    }
}
