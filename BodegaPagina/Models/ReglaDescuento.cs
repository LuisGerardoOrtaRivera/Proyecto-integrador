using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ReglaDescuento
{
    public int ReglaDescuentoId { get; set; }

    public string CodigoRegla { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string TipoRegla { get; set; } = null!;

    public decimal ValorDescuento { get; set; }

    public decimal? CompraMinima { get; set; }

    public decimal? DescuentoMaximo { get; set; }

    public bool Activa { get; set; }

    public virtual ICollection<Promocion> Promocion { get; set; } = new List<Promocion>();

    public virtual ICollection<PromocionReglaDescuento> PromocionReglaDescuento { get; set; } = new List<PromocionReglaDescuento>();
}
