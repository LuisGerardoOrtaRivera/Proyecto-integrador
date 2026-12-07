using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class DetalleSolicitudReabastecimiento
{
    public int DetalleSolicitudReabastecimientoId { get; set; }

    public int SolicitudReabastecimientoId { get; set; }

    public int ProductoId { get; set; }

    public decimal CantidadSolicitada { get; set; }

    public decimal? CantidadAprobada { get; set; }

    public decimal CantidadRecibida { get; set; }

    public int? DetalleOrdenCompraId { get; set; }

    public string? Observaciones { get; set; }

    public virtual DetalleOrdenCompra? DetalleOrdenCompra { get; set; }

    public virtual ICollection<MovimientoInventario> MovimientoInventario { get; set; } = new List<MovimientoInventario>();

    public virtual Producto Producto { get; set; } = null!;

    public virtual SolicitudReabastecimiento SolicitudReabastecimiento { get; set; } = null!;
}
