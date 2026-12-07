using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class DetalleDevolucion
{
    public int DetalleDevolucionId { get; set; }

    public int DevolucionId { get; set; }

    public int DetalleVentaId { get; set; }

    public int ProductoId { get; set; }

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal ImporteImpuesto { get; set; }

    public string CondicionProducto { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual ICollection<AjusteInventarioDevolucion> AjusteInventarioDevolucion { get; set; } = new List<AjusteInventarioDevolucion>();

    public virtual DetalleVenta DetalleVenta { get; set; } = null!;

    public virtual Devolucion Devolucion { get; set; } = null!;

    public virtual ICollection<MovimientoInventario> MovimientoInventario { get; set; } = new List<MovimientoInventario>();

    public virtual Producto Producto { get; set; } = null!;
}
