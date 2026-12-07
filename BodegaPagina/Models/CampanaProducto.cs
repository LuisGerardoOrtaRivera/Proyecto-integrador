using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class CampanaProducto
{
    public int CampanaProductoId { get; set; }

    public int CampanaPromocionalId { get; set; }

    public int ProductoId { get; set; }

    public int? PromocionId { get; set; }

    public decimal? PrecioOferta { get; set; }

    public decimal? DescuentoPorcentaje { get; set; }

    public decimal? LimiteUnidades { get; set; }

    public bool Activo { get; set; }

    public virtual CampanaPromocional CampanaPromocional { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;

    public virtual Promocion? Promocion { get; set; }
}
