using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Pais
{
    public int PaisId { get; set; }

    public string CodigoIso2 { get; set; } = null!;

    public string? CodigoIso3 { get; set; }

    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<Estado> Estado { get; set; } = new List<Estado>();
}
