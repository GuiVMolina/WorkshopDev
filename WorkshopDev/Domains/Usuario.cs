using System;
using System.Collections.Generic;

namespace WorkshopDev.Domains;

public partial class Usuario
{
    public int UsuarioID { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public byte[] Senha { get; set; } = null!;

    public string TipoUsuario { get; set; } = null!;

    public bool StatusUsuario { get; set; }

    public virtual ICollection<Inscricao> Inscricao { get; set; } = new List<Inscricao>();
}
