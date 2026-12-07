using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class PagoVenta
{
    public int PagoVentaId { get; set; }

    public int VentaId { get; set; }

    public int MetodoPagoId { get; set; }

    public int? TerminalPagoId { get; set; }

    public DateTime FechaHoraPago { get; set; }

    public decimal Importe { get; set; }

    public string? ReferenciaTransaccion { get; set; }

    public string EstadoPago { get; set; } = null!;

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual MetodoPago MetodoPago { get; set; } = null!;

    public virtual ICollection<Reembolso> Reembolso { get; set; } = new List<Reembolso>();

    public virtual TerminalPago? TerminalPago { get; set; }

    public virtual Venta Venta { get; set; } = null!;
}
