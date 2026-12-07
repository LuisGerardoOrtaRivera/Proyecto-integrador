using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ProductoImpuesto
{
    public int ProductoId { get; set; }

    public int ImpuestoId { get; set; }

    public DateOnly FechaInicioVigencia { get; set; }

    public DateOnly? FechaFinVigencia { get; set; }

    public bool EsIncluidoEnPrecio { get; set; }

    public virtual Impuesto Impuesto { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;
}
