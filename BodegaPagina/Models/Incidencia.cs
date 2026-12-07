using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Incidencia
{
    public int IncidenciaId { get; set; }

    public int TipoIncidenciaId { get; set; }

    public int UsuarioReportaId { get; set; }

    public int? UsuarioAsignadoId { get; set; }

    public int? SucursalId { get; set; }

    public string Estado { get; set; } = null!;

    public byte Prioridad { get; set; }

    public string Asunto { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public DateTime FechaReporte { get; set; }

    public DateTime? FechaLimiteResolucion { get; set; }

    public DateTime? FechaResolucion { get; set; }

    public string? Resolucion { get; set; }

    public int? CerradoPorUsuarioSistemaId { get; set; }

    public int? OrdenCompraId { get; set; }

    public int? RecepcionCompraId { get; set; }

    public int? AlmacenId { get; set; }

    public int? MovimientoInventarioId { get; set; }

    public int? VentaId { get; set; }

    public int? PagoVentaId { get; set; }

    public int? FacturaId { get; set; }

    public int? PedidoId { get; set; }

    public int? EntregaId { get; set; }

    public int? DevolucionId { get; set; }

    public int? ReembolsoId { get; set; }

    public int? CampanaPromocionalId { get; set; }

    public virtual Almacen? Almacen { get; set; }

    public virtual CampanaPromocional? CampanaPromocional { get; set; }

    public virtual UsuarioSistema? CerradoPorUsuarioSistema { get; set; }

    public virtual Devolucion? Devolucion { get; set; }

    public virtual Entrega? Entrega { get; set; }

    public virtual Factura? Factura { get; set; }

    public virtual MovimientoInventario? MovimientoInventario { get; set; }

    public virtual OrdenCompra? OrdenCompra { get; set; }

    public virtual PagoVenta? PagoVenta { get; set; }

    public virtual Pedido? Pedido { get; set; }

    public virtual RecepcionCompra? RecepcionCompra { get; set; }

    public virtual Reembolso? Reembolso { get; set; }

    public virtual Sucursal? Sucursal { get; set; }

    public virtual TipoIncidencia TipoIncidencia { get; set; } = null!;

    public virtual UsuarioSistema? UsuarioAsignado { get; set; }

    public virtual UsuarioSistema UsuarioReporta { get; set; } = null!;

    public virtual Venta? Venta { get; set; }
}
