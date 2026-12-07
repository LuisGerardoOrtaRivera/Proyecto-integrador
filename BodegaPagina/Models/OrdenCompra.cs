using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class OrdenCompra
{
    public int OrdenCompraId { get; set; }

    public string NumeroOrden { get; set; } = null!;

    public int ProveedorId { get; set; }

    public int SucursalId { get; set; }

    public int SolicitanteEmpleadoId { get; set; }

    public int? AprobadorEmpleadoId { get; set; }

    public DateTime FechaOrden { get; set; }

    public DateOnly? FechaEntregaEsperada { get; set; }

    public string Estado { get; set; } = null!;

    public string Moneda { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual Empleado? AprobadorEmpleado { get; set; }

    public virtual ICollection<DetalleOrdenCompra> DetalleOrdenCompra { get; set; } = new List<DetalleOrdenCompra>();

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual Proveedor Proveedor { get; set; } = null!;

    public virtual ICollection<RecepcionCompra> RecepcionCompra { get; set; } = new List<RecepcionCompra>();

    public virtual Empleado SolicitanteEmpleado { get; set; } = null!;

    public virtual Sucursal Sucursal { get; set; } = null!;
}
