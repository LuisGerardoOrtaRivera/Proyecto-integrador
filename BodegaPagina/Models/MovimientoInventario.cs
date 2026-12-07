using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class MovimientoInventario
{
    public int MovimientoInventarioId { get; set; }

    public int AlmacenId { get; set; }

    public int ProductoId { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public decimal? ExistenciaAnterior { get; set; }

    public decimal? ExistenciaPosterior { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public int? UsuarioSistemaId { get; set; }

    public int? DetalleRecepcionId { get; set; }

    public int? DetalleVentaId { get; set; }

    public int? DetallePedidoId { get; set; }

    public int? DetalleDevolucionId { get; set; }

    public int? DetalleSolicitudReabastecimientoId { get; set; }

    public int? ConteoInventarioId { get; set; }

    public Guid? TransferenciaId { get; set; }

    public string? Motivo { get; set; }

    public virtual ICollection<AjusteInventarioDevolucion> AjusteInventarioDevolucion { get; set; } = new List<AjusteInventarioDevolucion>();

    public virtual Almacen Almacen { get; set; } = null!;

    public virtual ICollection<ConteoInventario> ConteoInventario { get; set; } = new List<ConteoInventario>();

    public virtual ConteoInventario? ConteoInventarioNavigation { get; set; }

    public virtual DetalleDevolucion? DetalleDevolucion { get; set; }

    public virtual DetallePedido? DetallePedido { get; set; }

    public virtual DetalleRecepcion? DetalleRecepcion { get; set; }

    public virtual DetalleSolicitudReabastecimiento? DetalleSolicitudReabastecimiento { get; set; }

    public virtual DetalleVenta? DetalleVenta { get; set; }

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual Producto Producto { get; set; } = null!;

    public virtual UsuarioSistema? UsuarioSistema { get; set; }
}
