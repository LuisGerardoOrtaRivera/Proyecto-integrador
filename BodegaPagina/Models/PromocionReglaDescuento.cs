using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class PromocionReglaDescuento
{
    public int PromocionReglaDescuentoId { get; set; }

    public int PromocionId { get; set; }

    public int ReglaDescuentoId { get; set; }

    public byte Prioridad { get; set; }

    public bool Combinable { get; set; }

    public virtual Promocion Promocion { get; set; } = null!;

    public virtual ReglaDescuento ReglaDescuento { get; set; } = null!;
}
