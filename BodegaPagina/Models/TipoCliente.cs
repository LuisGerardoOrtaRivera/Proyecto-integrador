using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class TipoCliente
{
    public int TipoClienteId { get; set; }

    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool EsActivo { get; set; }

    public virtual ICollection<Cliente> Cliente { get; set; } = new List<Cliente>();
}
