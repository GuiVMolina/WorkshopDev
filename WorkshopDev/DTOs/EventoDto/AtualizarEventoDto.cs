namespace WorkshopDev.DTOs.EventoDto
{
    public class AtualizarEventoDto
    {
        public int EventoID { get; set; }
        public string Nome { get; set; } = null!;

        public string LocalEvento { get; set; } = null!;

        public DateTime DataEvento { get; set; }
        public bool? statusEvento { get; set; }
    }
}
