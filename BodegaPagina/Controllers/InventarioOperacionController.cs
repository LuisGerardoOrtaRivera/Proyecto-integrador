using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using BodegaPagina.Data;
using BodegaPagina.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BodegaPagina.Controllers;

[Authorize]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class InventarioOperacionController : Controller
{
    private const int TamanoPagina = 20;
    private readonly BodegaAurreraContext _context;

    public InventarioOperacionController(BodegaAurreraContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? sucursalId, int? almacenId, int pagina = 1)
    {
        string? errorFiltro = null;

        if (sucursalId.HasValue && !await _context.Sucursal.AsNoTracking().AnyAsync(s => s.SucursalId == sucursalId.Value))
        {
            errorFiltro = "La sucursal indicada no existe.";
        }

        if (almacenId.HasValue && !await _context.Almacen.AsNoTracking().AnyAsync(a =>
                a.AlmacenId == almacenId.Value && (!sucursalId.HasValue || a.SucursalId == sucursalId.Value)))
        {
            errorFiltro = "El almacén indicado no existe o no pertenece a la sucursal seleccionada.";
        }

        var consulta = _context.Inventario.AsNoTracking();
        if (sucursalId.HasValue)
        {
            consulta = consulta.Where(i => i.Almacen.SucursalId == sucursalId.Value);
        }
        if (almacenId.HasValue)
        {
            consulta = consulta.Where(i => i.AlmacenId == almacenId.Value);
        }

        var totalRegistros = await consulta.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)TamanoPagina));
        var paginaActual = Math.Clamp(pagina, 1, totalPaginas);
        var registros = await consulta
            .OrderBy(i => i.Almacen.Sucursal.Nombre)
            .ThenBy(i => i.Almacen.Nombre)
            .ThenBy(i => i.Producto.Nombre)
            .ThenBy(i => i.InventarioId)
            .Skip((paginaActual - 1) * TamanoPagina)
            .Take(TamanoPagina)
            .Select(i => new InventarioOperacionFilaViewModel
            {
                InventarioId = i.InventarioId,
                CodigoSucursal = i.Almacen.Sucursal.CodigoSucursal,
                NombreSucursal = i.Almacen.Sucursal.Nombre,
                CodigoAlmacen = i.Almacen.CodigoAlmacen,
                NombreAlmacen = i.Almacen.Nombre,
                Sku = i.Producto.Sku,
                NombreProducto = i.Producto.Nombre,
                Existencia = i.Existencia,
                CantidadReservada = i.CantidadReservada,
                PuntoReorden = i.PuntoReorden
            })
            .ToListAsync();

        return View(new InventarioOperacionViewModel
        {
            SucursalId = sucursalId,
            AlmacenId = almacenId,
            Pagina = paginaActual,
            TotalPaginas = totalPaginas,
            TotalRegistros = totalRegistros,
            ErrorFiltro = errorFiltro,
            Sucursales = await ObtenerSucursalesAsync(sucursalId),
            Almacenes = await ObtenerAlmacenesAsync(sucursalId, almacenId),
            Registros = registros
        });
    }

    [HttpGet]
    public async Task<IActionResult> Movimientos(
        int? sucursalId,
        int? almacenId,
        string? buscarProducto,
        string? tipoMovimiento,
        DateTime? desde,
        DateTime? hasta,
        int pagina = 1)
    {
        string? errorFiltro = null;
        buscarProducto = string.IsNullOrWhiteSpace(buscarProducto) ? null : buscarProducto.Trim();
        if (buscarProducto?.Length > 100)
        {
            buscarProducto = buscarProducto[..100];
        }

        if (sucursalId.HasValue && !await _context.Sucursal.AsNoTracking().AnyAsync(s => s.SucursalId == sucursalId.Value))
        {
            errorFiltro = "La sucursal indicada no existe.";
        }

        if (almacenId.HasValue && !await _context.Almacen.AsNoTracking().AnyAsync(a =>
                a.AlmacenId == almacenId.Value && (!sucursalId.HasValue || a.SucursalId == sucursalId.Value)))
        {
            errorFiltro = "El almacén indicado no existe o no pertenece a la sucursal seleccionada.";
        }

        var rangoInvalido = desde.HasValue && hasta.HasValue && desde.Value.Date > hasta.Value.Date;
        if (rangoInvalido)
        {
            errorFiltro = "La fecha inicial no puede ser posterior a la fecha final.";
        }

        var consulta = _context.MovimientoInventario.AsNoTracking();
        if (sucursalId.HasValue)
        {
            consulta = consulta.Where(m => m.Almacen.SucursalId == sucursalId.Value);
        }
        if (almacenId.HasValue)
        {
            consulta = consulta.Where(m => m.AlmacenId == almacenId.Value);
        }
        if (!string.IsNullOrWhiteSpace(buscarProducto))
        {
            var termino = buscarProducto;
            consulta = consulta.Where(m =>
                m.Producto.Sku.Contains(termino) ||
                m.Producto.Nombre.Contains(termino) ||
                (m.Motivo != null && m.Motivo.Contains(termino)));
        }
        if (!string.IsNullOrWhiteSpace(tipoMovimiento))
        {
            consulta = consulta.Where(m => m.TipoMovimiento == tipoMovimiento);
        }
        if (rangoInvalido)
        {
            consulta = consulta.Where(_ => false);
        }
        else
        {
            if (desde.HasValue)
            {
                var limiteInferior = desde.Value.Date;
                consulta = consulta.Where(m => m.FechaMovimiento >= limiteInferior);
            }
            if (hasta.HasValue)
            {
                if (hasta.Value.Date < DateTime.MaxValue.Date)
                {
                    var limiteSuperiorExclusivo = hasta.Value.Date.AddDays(1);
                    consulta = consulta.Where(m => m.FechaMovimiento < limiteSuperiorExclusivo);
                }
                else
                {
                    consulta = consulta.Where(m => m.FechaMovimiento <= DateTime.MaxValue);
                }
            }
        }

        var totalRegistros = await consulta.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)TamanoPagina));
        var paginaActual = Math.Clamp(pagina, 1, totalPaginas);
        var movimientos = await consulta
            .OrderByDescending(m => m.FechaMovimiento)
            .ThenByDescending(m => m.MovimientoInventarioId)
            .Skip((paginaActual - 1) * TamanoPagina)
            .Take(TamanoPagina)
            .Select(m => new MovimientoInventarioConsultaFilaViewModel
            {
                MovimientoInventarioId = m.MovimientoInventarioId,
                FechaMovimiento = m.FechaMovimiento,
                CodigoSucursal = m.Almacen.Sucursal.CodigoSucursal,
                NombreSucursal = m.Almacen.Sucursal.Nombre,
                CodigoAlmacen = m.Almacen.CodigoAlmacen,
                NombreAlmacen = m.Almacen.Nombre,
                Sku = m.Producto.Sku,
                NombreProducto = m.Producto.Nombre,
                TipoMovimiento = m.TipoMovimiento,
                Cantidad = m.Cantidad,
                ExistenciaAnterior = m.ExistenciaAnterior,
                ExistenciaPosterior = m.ExistenciaPosterior,
                Motivo = m.Motivo
            })
            .ToListAsync();

        return View(new MovimientosInventarioConsultaViewModel
        {
            SucursalId = sucursalId,
            AlmacenId = almacenId,
            BuscarProducto = buscarProducto,
            TipoMovimiento = tipoMovimiento,
            Desde = desde,
            Hasta = hasta,
            Pagina = paginaActual,
            TotalPaginas = totalPaginas,
            TotalRegistros = totalRegistros,
            ErrorFiltro = errorFiltro,
            Sucursales = await ObtenerSucursalesAsync(sucursalId),
            Almacenes = await ObtenerAlmacenesAsync(sucursalId, almacenId),
            TiposMovimiento = await ObtenerTiposMovimientoAsync(tipoMovimiento),
            Movimientos = movimientos
        });
    }

    private async Task<List<SelectListItem>> ObtenerSucursalesAsync(int? seleccionada)
    {
        var sucursales = await _context.Sucursal
            .AsNoTracking()
            .OrderBy(s => s.CodigoSucursal)
            .Select(s => new { s.SucursalId, s.CodigoSucursal, s.Nombre })
            .ToListAsync();

        return sucursales.Select(s => new SelectListItem
        {
            Value = s.SucursalId.ToString(CultureInfo.InvariantCulture),
            Text = $"{s.CodigoSucursal} - {s.Nombre}",
            Selected = seleccionada == s.SucursalId
        }).ToList();
    }

    private async Task<List<SelectListItem>> ObtenerAlmacenesAsync(int? sucursalId, int? seleccionado)
    {
        var consulta = _context.Almacen.AsNoTracking();
        if (sucursalId.HasValue)
        {
            consulta = consulta.Where(a => a.SucursalId == sucursalId.Value);
        }

        var almacenes = await consulta
            .OrderBy(a => a.CodigoAlmacen)
            .Select(a => new { a.AlmacenId, a.CodigoAlmacen, a.Nombre })
            .ToListAsync();

        return almacenes.Select(a => new SelectListItem
        {
            Value = a.AlmacenId.ToString(CultureInfo.InvariantCulture),
            Text = $"{a.CodigoAlmacen} - {a.Nombre}",
            Selected = seleccionado == a.AlmacenId
        }).ToList();
    }

    private async Task<List<SelectListItem>> ObtenerTiposMovimientoAsync(string? seleccionado)
    {
        var tipos = await _context.MovimientoInventario
            .AsNoTracking()
            .Select(m => m.TipoMovimiento)
            .Distinct()
            .OrderBy(tipo => tipo)
            .ToListAsync();

        return tipos.Select(tipo => new SelectListItem
        {
            Value = tipo,
            Text = tipo,
            Selected = string.Equals(seleccionado, tipo, StringComparison.Ordinal)
        }).ToList();
    }
}
