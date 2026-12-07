using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class PrecioProducto
{
    public int PrecioProductoId { get; set; }

    public int ListaPrecioId { get; set; }

    public int ProductoId { get; set; }

    public decimal Precio { get; set; }

    public decimal? PrecioAnterior { get; set; }

    public DateTime VigenciaInicio { get; set; }

    public DateTime? VigenciaFin { get; set; }

    public bool EsPrecioPorPeso { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaActualizacion { get; set; }

    public virtual ICollection<HistorialPrecio> HistorialPrecio { get; set; } = new List<HistorialPrecio>();

    public virtual ListaPrecio ListaPrecio { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;
}
