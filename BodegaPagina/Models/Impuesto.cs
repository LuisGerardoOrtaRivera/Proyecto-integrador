using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Impuesto
{
    public int ImpuestoId { get; set; }

    public string CodigoImpuesto { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string TipoImpuesto { get; set; } = null!;

    public decimal TasaPorcentaje { get; set; }

    public DateOnly FechaInicioVigencia { get; set; }

    public DateOnly? FechaFinVigencia { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<ProductoImpuesto> ProductoImpuesto { get; set; } = new List<ProductoImpuesto>();
}
