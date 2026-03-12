using System;
using System.Collections.Generic;

namespace WorkshopDev.Domains;

public partial class Evento
{
    public int EventoID { get; set; }

    public string Nome { get; set; } = null!;

    public DateTime DataEvento { get; set; }

    public string LocalEvento { get; set; } = null!;

    public bool StatusEvento { get; set; }

    public virtual ICollection<Inscricao> Inscricao { get; set; } = new List<Inscricao>();
}
