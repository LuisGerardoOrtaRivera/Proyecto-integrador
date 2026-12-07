using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class DetalleRecepcion
{
    public int DetalleRecepcionId { get; set; }

    public int RecepcionCompraId { get; set; }

    public int DetalleOrdenCompraId { get; set; }

    public int ProductoId { get; set; }

    public short NumeroLinea { get; set; }

    public decimal CantidadRecibida { get; set; }

    public decimal CantidadRechazada { get; set; }

    public string? Lote { get; set; }

    public DateOnly? FechaCaducidad { get; set; }

    public virtual DetalleOrdenCompra DetalleOrdenCompra { get; set; } = null!;

    public virtual ICollection<MovimientoInventario> MovimientoInventario { get; set; } = new List<MovimientoInventario>();

    public virtual RecepcionCompra RecepcionCompra { get; set; } = null!;
}
