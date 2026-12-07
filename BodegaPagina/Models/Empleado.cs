using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Empleado
{
    public int EmpleadoId { get; set; }

    public int EmpresaId { get; set; }

    public int? JefeEmpleadoId { get; set; }

    public string NumeroEmpleado { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string ApellidoPaterno { get; set; } = null!;

    public string? ApellidoMaterno { get; set; }

    public string? CorreoCorporativo { get; set; }

    public string? Telefono { get; set; }

    public DateOnly FechaContratacion { get; set; }

    public DateOnly? FechaBaja { get; set; }

    public string EstadoLaboral { get; set; } = null!;

    public DateTime FechaAlta { get; set; }

    public virtual ICollection<AutorizacionDevolucion> AutorizacionDevolucion { get; set; } = new List<AutorizacionDevolucion>();

    public virtual ICollection<ConteoInventario> ConteoInventario { get; set; } = new List<ConteoInventario>();

    public virtual ICollection<Devolucion> Devolucion { get; set; } = new List<Devolucion>();

    public virtual ICollection<EmpleadoDepartamento> EmpleadoDepartamento { get; set; } = new List<EmpleadoDepartamento>();

    public virtual ICollection<EmpleadoDireccion> EmpleadoDireccion { get; set; } = new List<EmpleadoDireccion>();

    public virtual ICollection<EmpleadoSucursal> EmpleadoSucursal { get; set; } = new List<EmpleadoSucursal>();

    public virtual Empresa Empresa { get; set; } = null!;

    public virtual ICollection<HistorialPrecio> HistorialPrecio { get; set; } = new List<HistorialPrecio>();

    public virtual ICollection<InspeccionDevolucion> InspeccionDevolucion { get; set; } = new List<InspeccionDevolucion>();

    public virtual ICollection<Empleado> InverseJefeEmpleado { get; set; } = new List<Empleado>();

    public virtual Empleado? JefeEmpleado { get; set; }

    public virtual ICollection<OrdenCompra> OrdenCompraAprobadorEmpleado { get; set; } = new List<OrdenCompra>();

    public virtual ICollection<OrdenCompra> OrdenCompraSolicitanteEmpleado { get; set; } = new List<OrdenCompra>();

    public virtual ICollection<RecepcionCompra> RecepcionCompra { get; set; } = new List<RecepcionCompra>();

    public virtual Repartidor? Repartidor { get; set; }

    public virtual ICollection<SolicitudReabastecimiento> SolicitudReabastecimiento { get; set; } = new List<SolicitudReabastecimiento>();

    public virtual ICollection<TurnoCaja> TurnoCajaEmpleadoApertura { get; set; } = new List<TurnoCaja>();

    public virtual ICollection<TurnoCaja> TurnoCajaEmpleadoCierre { get; set; } = new List<TurnoCaja>();

    public virtual ICollection<UsuarioSistema> UsuarioSistema { get; set; } = new List<UsuarioSistema>();
}
