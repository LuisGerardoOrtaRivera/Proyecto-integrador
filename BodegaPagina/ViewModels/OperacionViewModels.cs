using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BodegaPagina.ViewModels;

public sealed class PedidosIndexViewModel
{
    public string? Buscar { get; set; }
    public int? EstadoPedidoId { get; set; }
    public List<SelectListItem> EstadosPedido { get; set; } = new();
    public int Pagina { get; set; } = 1;
    public int TotalPaginas { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public IReadOnlyList<PedidoFilaViewModel> Pedidos { get; set; } = Array.Empty<PedidoFilaViewModel>();
}

public sealed class PedidoFilaViewModel
{
    public int PedidoId { get; set; }
    public string NumeroPedido { get; set; } = string.Empty;
    public string Cliente { get; set; } = string.Empty;
    public string Sucursal { get; set; } = string.Empty;
    public string CodigoEstado { get; set; } = string.Empty;
    public string NombreEstado { get; set; } = string.Empty;
    public bool EstadoActivo { get; set; }
    public DateTime FechaPedido { get; set; }
    public DateTime? FechaProgramadaEntrega { get; set; }
    public decimal Total { get; set; }
    public string Moneda { get; set; } = string.Empty;
}

public sealed class PedidoDetalleViewModel
{
    public int PedidoId { get; set; }
    public string NumeroPedido { get; set; } = string.Empty;
    public string Cliente { get; set; } = string.Empty;
    public string CodigoCliente { get; set; } = string.Empty;
    public string Sucursal { get; set; } = string.Empty;
    public string DireccionEntrega { get; set; } = string.Empty;
    public string CodigoEstado { get; set; } = string.Empty;
    public string NombreEstado { get; set; } = string.Empty;
    public bool EstadoActualActivo { get; set; }
    public DateTime FechaPedido { get; set; }
    public DateTime? FechaProgramadaEntrega { get; set; }
    public string CanalPedido { get; set; } = string.Empty;
    public string Moneda { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal DescuentoTotal { get; set; }
    public decimal ImpuestoTotal { get; set; }
    public decimal Total { get; set; }
    public string? Observaciones { get; set; }
    public int EstadoDestinoId { get; set; }
    [StringLength(500, ErrorMessage = "El comentario no puede exceder 500 caracteres.")]
    public string? ComentarioCambio { get; set; }
    public List<SelectListItem> EstadosDisponibles { get; set; } = new();
    public IReadOnlyList<PedidoLineaViewModel> Detalles { get; set; } = Array.Empty<PedidoLineaViewModel>();
    public IReadOnlyList<PedidoHistorialFilaViewModel> Historial { get; set; } = Array.Empty<PedidoHistorialFilaViewModel>();
}

public sealed class PedidoLineaViewModel
{
    public short NumeroLinea { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Producto { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public string Unidad { get; set; } = string.Empty;
    public decimal PrecioUnitario { get; set; }
    public decimal DescuentoImporte { get; set; }
    public decimal ImpuestoImporte { get; set; }
    public decimal TotalLinea { get; set; }
}

public sealed class PedidoHistorialFilaViewModel
{
    public DateTime FechaCambio { get; set; }
    public string EstadoAnterior { get; set; } = string.Empty;
    public string EstadoNuevo { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string? Comentario { get; set; }
}

public sealed class IncidenciasIndexViewModel
{
    public string? Buscar { get; set; }
    public string? Estado { get; set; }
    public List<SelectListItem> Estados { get; set; } = new();
    public int Pagina { get; set; } = 1;
    public int TotalPaginas { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public IReadOnlyList<IncidenciaFilaViewModel> Incidencias { get; set; } = Array.Empty<IncidenciaFilaViewModel>();
}

public sealed class IncidenciaFilaViewModel
{
    public int IncidenciaId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Asunto { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public byte Prioridad { get; set; }
    public DateTime FechaReporte { get; set; }
    public DateTime? FechaLimiteResolucion { get; set; }
    public string Reporta { get; set; } = string.Empty;
    public string? Asignado { get; set; }
    public string? Sucursal { get; set; }
    public string? NumeroPedido { get; set; }
}
