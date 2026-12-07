using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Promocion
{
    public int PromocionId { get; set; }

    public int? CampanaPromocionalId { get; set; }

    public int? ReglaDescuentoId { get; set; }

    public string CodigoPromocion { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string TipoDescuento { get; set; } = null!;

    public decimal ValorDescuento { get; set; }

    public decimal CompraMinima { get; set; }

    public decimal? DescuentoMaximo { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public bool Activa { get; set; }

    public virtual ICollection<CampanaProducto> CampanaProducto { get; set; } = new List<CampanaProducto>();

    public virtual CampanaPromocional? CampanaPromocional { get; set; }

    public virtual ICollection<ProductoPromocion> ProductoPromocion { get; set; } = new List<ProductoPromocion>();

    public virtual ICollection<PromocionReglaDescuento> PromocionReglaDescuento { get; set; } = new List<PromocionReglaDescuento>();

    public virtual ReglaDescuento? ReglaDescuento { get; set; }
}
