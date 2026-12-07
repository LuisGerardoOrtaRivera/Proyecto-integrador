using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class CodigoBarrasProducto
{
    public int CodigoBarrasProductoId { get; set; }

    public int ProductoId { get; set; }

    public string CodigoBarras { get; set; } = null!;

    public string TipoCodigo { get; set; } = null!;

    public DateOnly FechaInicioVigencia { get; set; }

    public DateOnly? FechaFinVigencia { get; set; }

    public bool Activo { get; set; }

    public virtual Producto Producto { get; set; } = null!;
}
