using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ConteoInventario
{
    public int ConteoInventarioId { get; set; }

    public int InventarioId { get; set; }

    public int ContadoPorEmpleadoId { get; set; }

    public short NumeroConteo { get; set; }

    public DateTime FechaConteo { get; set; }

    public decimal CantidadSistema { get; set; }

    public decimal CantidadFisica { get; set; }

    public decimal? Diferencia { get; set; }

    public int? MovimientoInventarioId { get; set; }

    public string? Observaciones { get; set; }

    public virtual Empleado ContadoPorEmpleado { get; set; } = null!;

    public virtual Inventario Inventario { get; set; } = null!;

    public virtual MovimientoInventario? MovimientoInventario { get; set; }

    public virtual ICollection<MovimientoInventario> MovimientoInventarioNavigation { get; set; } = new List<MovimientoInventario>();
}
