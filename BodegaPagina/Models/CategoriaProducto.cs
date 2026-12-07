using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class CategoriaProducto
{
    public int CategoriaProductoId { get; set; }

    public int? CategoriaPadreId { get; set; }

    public string CodigoCategoria { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    public virtual CategoriaProducto? CategoriaPadre { get; set; }

    public virtual ICollection<CategoriaProducto> InverseCategoriaPadre { get; set; } = new List<CategoriaProducto>();

    public virtual ICollection<ProductoCategoria> ProductoCategoria { get; set; } = new List<ProductoCategoria>();

    public virtual ICollection<SubcategoriaProducto> SubcategoriaProducto { get; set; } = new List<SubcategoriaProducto>();
}
