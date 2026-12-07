using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Caja
{
    public int CajaId { get; set; }

    public int SucursalId { get; set; }

    public string NumeroCaja { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string EstadoCaja { get; set; } = null!;

    public DateTime FechaAlta { get; set; }

    public DateTime? FechaBaja { get; set; }

    public virtual Sucursal Sucursal { get; set; } = null!;

    public virtual ICollection<TerminalPago> TerminalPago { get; set; } = new List<TerminalPago>();

    public virtual ICollection<TurnoCaja> TurnoCaja { get; set; } = new List<TurnoCaja>();
}
