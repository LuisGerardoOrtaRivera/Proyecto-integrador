using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class SubcategoriaProducto
{
    public int SubcategoriaProductoId { get; set; }

    public int CategoriaProductoId { get; set; }

    public string CodigoSubcategoria { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    public virtual CategoriaProducto CategoriaProducto { get; set; } = null!;

    public virtual ICollection<Producto> Producto { get; set; } = new List<Producto>();
}
