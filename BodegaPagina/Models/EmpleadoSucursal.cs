using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class EmpleadoSucursal
{
    public int EmpleadoId { get; set; }

    public int SucursalId { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public bool EsPrincipal { get; set; }

    public string? MotivoAsignacion { get; set; }

    public virtual Empleado Empleado { get; set; } = null!;

    public virtual Sucursal Sucursal { get; set; } = null!;
}
