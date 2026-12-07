using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class AutorizacionDevolucion
{
    public int AutorizacionDevolucionId { get; set; }

    public int DevolucionId { get; set; }

    public int EmpleadoId { get; set; }

    public DateTime FechaDecision { get; set; }

    public string Decision { get; set; } = null!;

    public decimal? ImporteMaximoAutorizado { get; set; }

    public string? Comentario { get; set; }

    public virtual Devolucion Devolucion { get; set; } = null!;

    public virtual Empleado Empleado { get; set; } = null!;
}
