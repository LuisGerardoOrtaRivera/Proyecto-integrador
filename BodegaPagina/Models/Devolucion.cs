using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Devolucion
{
    public int DevolucionId { get; set; }

    public string NumeroDevolucion { get; set; } = null!;

    public int VentaId { get; set; }

    public int? PedidoId { get; set; }

    public int? ClienteId { get; set; }

    public int SucursalId { get; set; }

    public int EmpleadoId { get; set; }

    public int TipoDevolucionId { get; set; }

    public int MotivoDevolucionId { get; set; }

    public int EstadoDevolucionId { get; set; }

    public DateTime FechaSolicitud { get; set; }

    public DateTime? FechaResolucion { get; set; }

    public string? Observaciones { get; set; }

    public virtual ICollection<AutorizacionDevolucion> AutorizacionDevolucion { get; set; } = new List<AutorizacionDevolucion>();

    public virtual Cliente? Cliente { get; set; }

    public virtual ICollection<DetalleDevolucion> DetalleDevolucion { get; set; } = new List<DetalleDevolucion>();

    public virtual Empleado Empleado { get; set; } = null!;

    public virtual EstadoDevolucion EstadoDevolucion { get; set; } = null!;

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual ICollection<InspeccionDevolucion> InspeccionDevolucion { get; set; } = new List<InspeccionDevolucion>();

    public virtual MotivoDevolucion MotivoDevolucion { get; set; } = null!;

    public virtual Pedido? Pedido { get; set; }

    public virtual ICollection<Reembolso> Reembolso { get; set; } = new List<Reembolso>();

    public virtual Sucursal Sucursal { get; set; } = null!;

    public virtual TipoDevolucion TipoDevolucion { get; set; } = null!;

    public virtual Venta Venta { get; set; } = null!;
}
