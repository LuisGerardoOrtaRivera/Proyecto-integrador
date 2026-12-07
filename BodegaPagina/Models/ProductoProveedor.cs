using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ProductoProveedor
{
    public int ProductoProveedorId { get; set; }

    public int ProveedorId { get; set; }

    public int ProductoId { get; set; }

    public string? CodigoProductoProveedor { get; set; }

    public decimal CostoUnitario { get; set; }

    public string Moneda { get; set; } = null!;

    public decimal CantidadMinimaCompra { get; set; }

    public int DiasEntrega { get; set; }

    public bool EsProveedorPreferido { get; set; }

    public bool Activo { get; set; }

    public DateOnly FechaVigenciaDesde { get; set; }

    public DateOnly? FechaVigenciaHasta { get; set; }

    public virtual ICollection<DetalleOrdenCompra> DetalleOrdenCompra { get; set; } = new List<DetalleOrdenCompra>();

    public virtual Producto Producto { get; set; } = null!;

    public virtual Proveedor Proveedor { get; set; } = null!;
}
