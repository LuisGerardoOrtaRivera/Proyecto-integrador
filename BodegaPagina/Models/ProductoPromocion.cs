using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ProductoPromocion
{
    public int PromocionId { get; set; }

    public int ProductoId { get; set; }

    public decimal? DescuentoEspecifico { get; set; }

    public DateTime FechaAlta { get; set; }

    public virtual Producto Producto { get; set; } = null!;

    public virtual Promocion Promocion { get; set; } = null!;
}
