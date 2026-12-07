using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class HistorialPrecio
{
    public int HistorialPrecioId { get; set; }

    public int PrecioProductoId { get; set; }

    public decimal? PrecioAnterior { get; set; }

    public decimal PrecioNuevo { get; set; }

    public DateTime FechaEfectiva { get; set; }

    public DateTime FechaRegistro { get; set; }

    public string Motivo { get; set; } = null!;

    public int? EmpleadoId { get; set; }

    public virtual Empleado? Empleado { get; set; }

    public virtual PrecioProducto PrecioProducto { get; set; } = null!;
}
