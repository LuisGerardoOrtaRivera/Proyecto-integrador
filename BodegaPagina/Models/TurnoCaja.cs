using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class TurnoCaja
{
    public int TurnoCajaId { get; set; }

    public int CajaId { get; set; }

    public int EmpleadoAperturaId { get; set; }

    public int? EmpleadoCierreId { get; set; }

    public DateTime FechaHoraApertura { get; set; }

    public DateTime? FechaHoraCierre { get; set; }

    public decimal FondoInicial { get; set; }

    public decimal? EfectivoContadoCierre { get; set; }

    public string EstadoTurno { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual Caja Caja { get; set; } = null!;

    public virtual Empleado EmpleadoApertura { get; set; } = null!;

    public virtual Empleado? EmpleadoCierre { get; set; }

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
