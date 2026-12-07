using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class UsuarioSistema
{
    public int UsuarioSistemaId { get; set; }

    public int EmpleadoId { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string HashContrasena { get; set; } = null!;

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? UltimoAcceso { get; set; }

    public virtual ICollection<BitacoraAuditoria> BitacoraAuditoria { get; set; } = new List<BitacoraAuditoria>();

    public virtual ICollection<CampanaPromocional> CampanaPromocional { get; set; } = new List<CampanaPromocional>();

    public virtual Empleado Empleado { get; set; } = null!;

    public virtual ICollection<HistorialEstadoPedido> HistorialEstadoPedido { get; set; } = new List<HistorialEstadoPedido>();

    public virtual ICollection<Incidencia> IncidenciaCerradoPorUsuarioSistema { get; set; } = new List<Incidencia>();

    public virtual ICollection<Incidencia> IncidenciaUsuarioAsignado { get; set; } = new List<Incidencia>();

    public virtual ICollection<Incidencia> IncidenciaUsuarioReporta { get; set; } = new List<Incidencia>();

    public virtual ICollection<MovimientoInventario> MovimientoInventario { get; set; } = new List<MovimientoInventario>();

    public virtual ICollection<Producto> Producto { get; set; } = new List<Producto>();

    public virtual ICollection<RolPermiso> RolPermiso { get; set; } = new List<RolPermiso>();

    public virtual ICollection<SeguimientoEntrega> SeguimientoEntrega { get; set; } = new List<SeguimientoEntrega>();

    public virtual ICollection<SolicitudReabastecimiento> SolicitudReabastecimiento { get; set; } = new List<SolicitudReabastecimiento>();

    public virtual ICollection<UsuarioRol> UsuarioRolAsignadoPorUsuarioSistema { get; set; } = new List<UsuarioRol>();

    public virtual ICollection<UsuarioRol> UsuarioRolUsuarioSistema { get; set; } = new List<UsuarioRol>();
}
