using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class SeguimientoEntrega
{
    public int SeguimientoEntregaId { get; set; }

    public int EntregaId { get; set; }

    public int EstadoPedidoId { get; set; }

    public DateTime FechaEvento { get; set; }

    public int? RepartidorId { get; set; }

    public int? UsuarioSistemaId { get; set; }

    public decimal? Latitud { get; set; }

    public decimal? Longitud { get; set; }

    public string? Descripcion { get; set; }

    public virtual Entrega Entrega { get; set; } = null!;

    public virtual EstadoPedido EstadoPedido { get; set; } = null!;

    public virtual Repartidor? Repartidor { get; set; }

    public virtual UsuarioSistema? UsuarioSistema { get; set; }
}
