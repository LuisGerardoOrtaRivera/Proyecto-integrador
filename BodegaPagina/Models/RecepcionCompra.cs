using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class RecepcionCompra
{
    public int RecepcionCompraId { get; set; }

    public int OrdenCompraId { get; set; }

    public int AlmacenId { get; set; }

    public string NumeroRecepcion { get; set; } = null!;

    public DateTime FechaRecepcion { get; set; }

    public int RecibidoPorEmpleadoId { get; set; }

    public string? NumeroRemisionProveedor { get; set; }

    public string Estado { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual Almacen Almacen { get; set; } = null!;

    public virtual ICollection<DetalleRecepcion> DetalleRecepcion { get; set; } = new List<DetalleRecepcion>();

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual OrdenCompra OrdenCompra { get; set; } = null!;

    public virtual Empleado RecibidoPorEmpleado { get; set; } = null!;
}
