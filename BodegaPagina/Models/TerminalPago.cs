using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class TerminalPago
{
    public int TerminalPagoId { get; set; }

    public int CajaId { get; set; }

    public string NumeroTerminal { get; set; } = null!;

    public string? ProveedorTerminal { get; set; }

    public string? NumeroSerie { get; set; }

    public string EstadoTerminal { get; set; } = null!;

    public DateTime FechaAlta { get; set; }

    public DateTime? FechaBaja { get; set; }

    public virtual Caja Caja { get; set; } = null!;

    public virtual ICollection<PagoVenta> PagoVenta { get; set; } = new List<PagoVenta>();
}
