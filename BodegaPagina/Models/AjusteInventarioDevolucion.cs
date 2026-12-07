using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class AjusteInventarioDevolucion
{
    public int AjusteInventarioDevolucionId { get; set; }

    public int DetalleDevolucionId { get; set; }

    public int ProductoId { get; set; }

    public int AlmacenId { get; set; }

    public int? MovimientoInventarioId { get; set; }

    public string TipoAjuste { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public decimal? CostoUnitario { get; set; }

    public DateTime FechaAjuste { get; set; }

    public string? Observaciones { get; set; }

    public virtual Almacen Almacen { get; set; } = null!;

    public virtual DetalleDevolucion DetalleDevolucion { get; set; } = null!;

    public virtual MovimientoInventario? MovimientoInventario { get; set; }

    public virtual Producto Producto { get; set; } = null!;
}
