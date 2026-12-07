using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class EmpleadoDepartamento
{
    public int EmpleadoId { get; set; }

    public int DepartamentoId { get; set; }

    public int PuestoId { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public string TipoAsignacion { get; set; } = null!;

    public virtual Departamento Departamento { get; set; } = null!;

    public virtual Empleado Empleado { get; set; } = null!;

    public virtual Puesto Puesto { get; set; } = null!;
}
