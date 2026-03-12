using System;
using System.Collections.Generic;

namespace WorkshopDev.Domains;

public partial class Inscricao
{
    public int InscricaoID { get; set; }

    public int? UsuarioID { get; set; }

    public int? EventoID { get; set; }

    public virtual Evento? Evento { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
