using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class InspeccionDevolucion
{
    public int InspeccionDevolucionId { get; set; }

    public int DevolucionId { get; set; }

    public int EmpleadoId { get; set; }

    public DateTime FechaInspeccion { get; set; }

    public string Resultado { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual Devolucion Devolucion { get; set; } = null!;

    public virtual Empleado Empleado { get; set; } = null!;
}
