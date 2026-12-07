using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ZonaOperativa
{
    public int ZonaOperativaId { get; set; }

    public int RegionId { get; set; }

    public string CodigoZona { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activa { get; set; }

    public virtual Region Region { get; set; } = null!;

    public virtual ICollection<Sucursal> Sucursal { get; set; } = new List<Sucursal>();
}
