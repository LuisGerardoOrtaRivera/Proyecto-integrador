using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class EmpleadoDireccion
{
    public int EmpleadoDireccionId { get; set; }

    public int EmpleadoId { get; set; }

    public int DireccionId { get; set; }

    public int TipoDireccionId { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public bool EsPrincipal { get; set; }

    public virtual Direccion Direccion { get; set; } = null!;

    public virtual Empleado Empleado { get; set; } = null!;

    public virtual TipoDireccion TipoDireccion { get; set; } = null!;
}
