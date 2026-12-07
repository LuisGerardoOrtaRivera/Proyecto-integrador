using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class DetallePedido
{
    public int DetallePedidoId { get; set; }

    public int PedidoId { get; set; }

    public int ProductoId { get; set; }

    public int UnidadMedidaId { get; set; }

    public short NumeroLinea { get; set; }

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal DescuentoImporte { get; set; }

    public decimal ImpuestoImporte { get; set; }

    public decimal TotalLinea { get; set; }

    public string? Nota { get; set; }

    public virtual ICollection<MovimientoInventario> MovimientoInventario { get; set; } = new List<MovimientoInventario>();

    public virtual Pedido Pedido { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;

    public virtual UnidadMedida UnidadMedida { get; set; } = null!;
}
