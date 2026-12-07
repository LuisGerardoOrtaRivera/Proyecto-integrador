using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class EstadoPedido
{
    public int EstadoPedidoId { get; set; }

    public string CodigoEstado { get; set; } = null!;

    public string NombreEstado { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool EsFinal { get; set; }

    public bool EsActivo { get; set; }

    public short OrdenVisual { get; set; }

    public virtual ICollection<HistorialEstadoPedido> HistorialEstadoPedidoEstadoPedido { get; set; } = new List<HistorialEstadoPedido>();

    public virtual ICollection<HistorialEstadoPedido> HistorialEstadoPedidoEstadoPedidoAnterior { get; set; } = new List<HistorialEstadoPedido>();

    public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();

    public virtual ICollection<SeguimientoEntrega> SeguimientoEntrega { get; set; } = new List<SeguimientoEntrega>();
}
