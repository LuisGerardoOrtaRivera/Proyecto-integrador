using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ProductoCategoria
{
    public int ProductoId { get; set; }

    public int CategoriaProductoId { get; set; }

    public DateTime FechaAsignacion { get; set; }

    public virtual CategoriaProducto CategoriaProducto { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;
}
