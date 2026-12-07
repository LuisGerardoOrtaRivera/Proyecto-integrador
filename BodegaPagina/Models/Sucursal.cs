using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Sucursal
{
    public int SucursalId { get; set; }

    public int EmpresaId { get; set; }

    public int TipoSucursalId { get; set; }

    public int ZonaOperativaId { get; set; }

    public int DireccionId { get; set; }

    public string CodigoSucursal { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Telefono { get; set; }

    public DateOnly? FechaApertura { get; set; }

    public DateOnly? FechaCierre { get; set; }

    public bool Activa { get; set; }

    public DateTime FechaAlta { get; set; }

    public virtual ICollection<Almacen> Almacen { get; set; } = new List<Almacen>();

    public virtual ICollection<Caja> Caja { get; set; } = new List<Caja>();

    public virtual ICollection<Departamento> Departamento { get; set; } = new List<Departamento>();

    public virtual ICollection<Devolucion> Devolucion { get; set; } = new List<Devolucion>();

    public virtual Direccion Direccion { get; set; } = null!;

    public virtual ICollection<EmpleadoSucursal> EmpleadoSucursal { get; set; } = new List<EmpleadoSucursal>();

    public virtual Empresa Empresa { get; set; } = null!;

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual ICollection<OrdenCompra> OrdenCompra { get; set; } = new List<OrdenCompra>();

    public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();

    public virtual ICollection<RutaEntrega> RutaEntrega { get; set; } = new List<RutaEntrega>();

    public virtual TipoSucursal TipoSucursal { get; set; } = null!;

    public virtual ICollection<Vehiculo> Vehiculo { get; set; } = new List<Vehiculo>();

    public virtual ICollection<ZonaEntrega> ZonaEntrega { get; set; } = new List<ZonaEntrega>();

    public virtual ZonaOperativa ZonaOperativa { get; set; } = null!;
}
