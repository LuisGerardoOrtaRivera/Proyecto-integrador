using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Venta
{
    public int VentaId { get; set; }

    public int TurnoCajaId { get; set; }

    public int? ClienteId { get; set; }

    public int? PedidoId { get; set; }

    public DateTime FechaHoraVenta { get; set; }

    public string Folio { get; set; } = null!;

    public string EstadoVenta { get; set; } = null!;

    public decimal Subtotal { get; set; }

    public decimal DescuentoTotal { get; set; }

    public decimal ImpuestoTotal { get; set; }

    public decimal Total { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual ICollection<ClienteCupon> ClienteCupon { get; set; } = new List<ClienteCupon>();

    public virtual ICollection<DetalleVenta> DetalleVenta { get; set; } = new List<DetalleVenta>();

    public virtual ICollection<Devolucion> Devolucion { get; set; } = new List<Devolucion>();

    public virtual ICollection<Factura> Factura { get; set; } = new List<Factura>();

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual ICollection<MovimientoPuntos> MovimientoPuntos { get; set; } = new List<MovimientoPuntos>();

    public virtual ICollection<PagoVenta> PagoVenta { get; set; } = new List<PagoVenta>();

    public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();

    public virtual Pedido? PedidoNavigation { get; set; }

    public virtual TurnoCaja TurnoCaja { get; set; } = null!;
}
