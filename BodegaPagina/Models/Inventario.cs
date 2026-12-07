using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Inventario
{
    public int InventarioId { get; set; }

    public int AlmacenId { get; set; }

    public int ProductoId { get; set; }

    public decimal Existencia { get; set; }

    public decimal CantidadReservada { get; set; }

    public decimal PuntoReorden { get; set; }

    public decimal StockSeguridad { get; set; }

    public DateTime? FechaUltimoMovimiento { get; set; }

    public virtual Almacen Almacen { get; set; } = null!;

    public virtual ICollection<ConteoInventario> ConteoInventario { get; set; } = new List<ConteoInventario>();

    public virtual Producto Producto { get; set; } = null!;
}
