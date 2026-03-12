namespace WorkshopDev.DTOs.EventoDto
{
    public class LerEventoDto
    {
        public string Nome { get; set; } = null!;

        public string LocalEvento { get; set; } = null!;

        public DateTime DataEvento { get; set; }

        public bool StatusEvento { get; set; }
    }
}
