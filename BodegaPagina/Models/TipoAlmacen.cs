using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class TipoAlmacen
{
    public int TipoAlmacenId { get; set; }

    public string CodigoTipoAlmacen { get; set; } = null!;

    public string NombreTipoAlmacen { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool EsRefrigerado { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Almacen> Almacen { get; set; } = new List<Almacen>();
}
