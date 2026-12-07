using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Pedido
{
    public int PedidoId { get; set; }

    public string NumeroPedido { get; set; } = null!;

    public int ClienteId { get; set; }

    public int SucursalId { get; set; }

    public int DireccionId { get; set; }

    public int? VentaId { get; set; }

    public int EstadoPedidoId { get; set; }

    public DateTime FechaPedido { get; set; }

    public DateTime? FechaProgramadaEntrega { get; set; }

    public string CanalPedido { get; set; } = null!;

    public string Moneda { get; set; } = null!;

    public decimal Subtotal { get; set; }

    public decimal DescuentoTotal { get; set; }

    public decimal ImpuestoTotal { get; set; }

    public decimal Total { get; set; }

    public string? Observaciones { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual ICollection<DetallePedido> DetallePedido { get; set; } = new List<DetallePedido>();

    public virtual ICollection<Devolucion> Devolucion { get; set; } = new List<Devolucion>();

    public virtual Direccion Direccion { get; set; } = null!;

    public virtual Entrega? Entrega { get; set; }

    public virtual EstadoPedido EstadoPedido { get; set; } = null!;

    public virtual ICollection<HistorialEstadoPedido> HistorialEstadoPedido { get; set; } = new List<HistorialEstadoPedido>();

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual Sucursal Sucursal { get; set; } = null!;

    public virtual Venta? Venta { get; set; }

    public virtual ICollection<Venta> VentaNavigation { get; set; } = new List<Venta>();
}
