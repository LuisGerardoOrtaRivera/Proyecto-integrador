using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class DetalleOrdenCompra
{
    public int DetalleOrdenCompraId { get; set; }

    public int OrdenCompraId { get; set; }

    public int ProductoId { get; set; }

    public int ProductoProveedorId { get; set; }

    public short NumeroLinea { get; set; }

    public decimal CantidadSolicitada { get; set; }

    public decimal CostoUnitario { get; set; }

    public decimal DescuentoPorcentaje { get; set; }

    public decimal ImpuestoPorcentaje { get; set; }

    public virtual ICollection<DetalleRecepcion> DetalleRecepcion { get; set; } = new List<DetalleRecepcion>();

    public virtual ICollection<DetalleSolicitudReabastecimiento> DetalleSolicitudReabastecimiento { get; set; } = new List<DetalleSolicitudReabastecimiento>();

    public virtual OrdenCompra OrdenCompra { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;

    public virtual ProductoProveedor ProductoProveedor { get; set; } = null!;
}
