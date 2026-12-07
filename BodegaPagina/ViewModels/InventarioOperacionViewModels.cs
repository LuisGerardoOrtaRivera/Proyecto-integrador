using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BodegaPagina.ViewModels;

public sealed class InventarioOperacionViewModel
{
    public int? SucursalId { get; set; }
    public int? AlmacenId { get; set; }
    public int Pagina { get; set; } = 1;
    public int TotalPaginas { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public string? ErrorFiltro { get; set; }
    public List<SelectListItem> Sucursales { get; set; } = new();
    public List<SelectListItem> Almacenes { get; set; } = new();
    public IReadOnlyList<InventarioOperacionFilaViewModel> Registros { get; set; } = Array.Empty<InventarioOperacionFilaViewModel>();
}

public sealed class InventarioOperacionFilaViewModel
{
    public int InventarioId { get; set; }
    public string CodigoSucursal { get; set; } = string.Empty;
    public string NombreSucursal { get; set; } = string.Empty;
    public string CodigoAlmacen { get; set; } = string.Empty;
    public string NombreAlmacen { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string NombreProducto { get; set; } = string.Empty;
    public decimal Existencia { get; set; }
    public decimal CantidadReservada { get; set; }
    public decimal PuntoReorden { get; set; }
    public decimal Disponible => Existencia - CantidadReservada;
    public bool RequiereReorden => Existencia <= PuntoReorden;
}

public sealed class MovimientosInventarioConsultaViewModel
{
    public int? SucursalId { get; set; }
    public int? AlmacenId { get; set; }
    public string? BuscarProducto { get; set; }
    public string? TipoMovimiento { get; set; }
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public int Pagina { get; set; } = 1;
    public int TotalPaginas { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public string? ErrorFiltro { get; set; }
    public List<SelectListItem> Sucursales { get; set; } = new();
    public List<SelectListItem> Almacenes { get; set; } = new();
    public List<SelectListItem> TiposMovimiento { get; set; } = new();
    public IReadOnlyList<MovimientoInventarioConsultaFilaViewModel> Movimientos { get; set; } = Array.Empty<MovimientoInventarioConsultaFilaViewModel>();
}

public sealed class MovimientoInventarioConsultaFilaViewModel
{
    public int MovimientoInventarioId { get; set; }
    public DateTime FechaMovimiento { get; set; }
    public string CodigoSucursal { get; set; } = string.Empty;
    public string NombreSucursal { get; set; } = string.Empty;
    public string CodigoAlmacen { get; set; } = string.Empty;
    public string NombreAlmacen { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string NombreProducto { get; set; } = string.Empty;
    public string TipoMovimiento { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal? ExistenciaAnterior { get; set; }
    public decimal? ExistenciaPosterior { get; set; }
    public string? Motivo { get; set; }
}
