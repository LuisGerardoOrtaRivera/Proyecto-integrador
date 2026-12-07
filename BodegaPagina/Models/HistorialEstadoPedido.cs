using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class HistorialEstadoPedido
{
    public int HistorialEstadoPedidoId { get; set; }

    public int PedidoId { get; set; }

    public int? EstadoPedidoAnteriorId { get; set; }

    public int EstadoPedidoId { get; set; }

    public DateTime FechaCambio { get; set; }

    public int? UsuarioSistemaId { get; set; }

    public string? Comentario { get; set; }

    public virtual EstadoPedido EstadoPedido { get; set; } = null!;

    public virtual EstadoPedido? EstadoPedidoAnterior { get; set; }

    public virtual Pedido Pedido { get; set; } = null!;

    public virtual UsuarioSistema? UsuarioSistema { get; set; }
}
