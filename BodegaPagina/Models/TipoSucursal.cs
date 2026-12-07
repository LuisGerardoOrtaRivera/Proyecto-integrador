using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class TipoSucursal
{
    public int TipoSucursalId { get; set; }

    public string CodigoTipo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Sucursal> Sucursal { get; set; } = new List<Sucursal>();
}
