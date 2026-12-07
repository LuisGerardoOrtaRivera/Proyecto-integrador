using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class MetodoReembolso
{
    public int MetodoReembolsoId { get; set; }

    public string CodigoMetodo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool RequiereReferencia { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Reembolso> Reembolso { get; set; } = new List<Reembolso>();
}
