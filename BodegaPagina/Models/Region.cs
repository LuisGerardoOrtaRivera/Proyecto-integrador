using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Region
{
    public int RegionId { get; set; }

    public int EmpresaId { get; set; }

    public string CodigoRegion { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Responsable { get; set; }

    public bool Activa { get; set; }

    public virtual Empresa Empresa { get; set; } = null!;

    public virtual ICollection<ZonaOperativa> ZonaOperativa { get; set; } = new List<ZonaOperativa>();
}
