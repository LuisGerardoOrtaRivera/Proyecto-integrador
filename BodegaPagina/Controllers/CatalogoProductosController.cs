using System;
using System.Collections.Generic;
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
public sealed class CatalogoProductosController : Controller
{
    private const int TamanoPagina = 20;
    private readonly BodegaAurreraContext _context;

    public CatalogoProductosController(BodegaAurreraContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? buscar, int? marcaId, int? categoriaProductoId, int pagina = 1)
    {
        buscar = string.IsNullOrWhiteSpace(buscar) ? null : buscar.Trim();
        if (buscar?.Length > 200)
        {
            buscar = buscar[..200];
        }

        var ahora = DateTime.Now;
        var hoy = DateOnly.FromDateTime(ahora);
        var listaResult = await ResolverListaGeneralAsync(hoy);
        var consulta = _context.Producto.AsNoTracking();

        if (buscar is not null)
        {
            var termino = buscar;
            consulta = consulta.Where(p =>
                p.Nombre.Contains(termino) ||
                p.Sku.Contains(termino) ||
                p.CodigoBarrasProducto.Any(c =>
                    c.Activo &&
                    c.FechaInicioVigencia <= hoy &&
                    (c.FechaFinVigencia == null || c.FechaFinVigencia >= hoy) &&
                    c.CodigoBarras.Contains(termino)));
        }
        if (marcaId.HasValue)
        {
            consulta = consulta.Where(p => p.MarcaId == marcaId.Value);
        }
        if (categoriaProductoId.HasValue)
        {
            consulta = consulta.Where(p =>
                p.ProductoCategoria.Any(pc => pc.CategoriaProductoId == categoriaProductoId.Value) ||
                (p.SubcategoriaProducto != null && p.SubcategoriaProducto.CategoriaProductoId == categoriaProductoId.Value));
        }

        var totalRegistros = await consulta.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)TamanoPagina));
        var paginaActual = Math.Clamp(pagina, 1, totalPaginas);
        var productos = await consulta
            .OrderBy(p => p.Nombre)
            .ThenBy(p => p.Sku)
            .ThenBy(p => p.ProductoId)
            .Skip((paginaActual - 1) * TamanoPagina)
            .Take(TamanoPagina)
            .Select(p => new ProductoCatalogoFilaViewModel
            {
                ProductoId = p.ProductoId,
                Sku = p.Sku,
                Nombre = p.Nombre,
                Estado = p.Estado,
                Marca = p.Marca == null ? null : p.Marca.Nombre,
                NombreSubcategoria = p.SubcategoriaProducto == null ? null : p.SubcategoriaProducto.Nombre,
                CategoriaSubcategoria = p.SubcategoriaProducto == null ? null : p.SubcategoriaProducto.CategoriaProducto.Nombre
            })
            .ToListAsync();

        if (productos.Count > 0)
        {
            var ids = productos.Select(p => p.ProductoId).ToArray();
            await CargarCategoriasAsync(productos, ids);
            await CargarCodigosBarrasAsync(productos, ids, hoy);
            await CargarImpuestosAsync(productos, ids, hoy);
            if (listaResult.Lista is not null)
            {
                await CargarPreciosAsync(productos, ids, listaResult.Lista.ListaPrecioId, ahora);
            }
        }

        return View(new CatalogoProductosIndexViewModel
        {
            Buscar = buscar,
            MarcaId = marcaId,
            CategoriaProductoId = categoriaProductoId,
            Pagina = paginaActual,
            TotalPaginas = totalPaginas,
            TotalRegistros = totalRegistros,
            ListaGeneralEtiqueta = listaResult.Lista is null ? null : $"{listaResult.Lista.CodigoLista} - {listaResult.Lista.Nombre}",
            AvisoPrecio = listaResult.Aviso,
            Marcas = await ObtenerMarcasAsync(marcaId),
            Categorias = await ObtenerCategoriasAsync(categoriaProductoId),
            Productos = productos
        });
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        var producto = await _context.Producto
            .AsNoTracking()
            .Where(p => p.ProductoId == id)
            .Select(p => new CatalogoProductoDetalleViewModel
            {
                ProductoId = p.ProductoId,
                Sku = p.Sku,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Estado = p.Estado,
                Marca = p.Marca == null ? null : p.Marca.Nombre,
                NombreSubcategoria = p.SubcategoriaProducto == null ? null : p.SubcategoriaProducto.Nombre,
                CategoriaSubcategoria = p.SubcategoriaProducto == null ? null : p.SubcategoriaProducto.CategoriaProducto.Nombre,
                UnidadMedida = p.UnidadMedida.Nombre,
                AbreviaturaUnidad = p.UnidadMedida.Abreviatura,
                ControlaInventario = p.ControlaInventario,
                EsPesable = p.EsPesable,
                PermiteVentaFraccionada = p.PermiteVentaFraccionada,
                DiasVidaUtil = p.DiasVidaUtil
            })
            .SingleOrDefaultAsync();

        if (producto is null)
        {
            return NotFound();
        }

        var ahora = DateTime.Now;
        var hoy = DateOnly.FromDateTime(ahora);
        var listaResult = await ResolverListaGeneralAsync(hoy);
        producto.ListaGeneralEtiqueta = listaResult.Lista is null
            ? null
            : $"{listaResult.Lista.CodigoLista} - {listaResult.Lista.Nombre}";
        producto.AvisoPrecio = listaResult.Aviso;

        if (listaResult.Lista is not null)
        {
            var precio = await _context.PrecioProducto
                .AsNoTracking()
                .Where(pp => pp.ProductoId == id &&
                             pp.ListaPrecioId == listaResult.Lista.ListaPrecioId &&
                             pp.Activo &&
                             pp.VigenciaInicio <= ahora &&
                             (pp.VigenciaFin == null || pp.VigenciaFin >= ahora))
                .OrderByDescending(pp => pp.VigenciaInicio)
                .ThenByDescending(pp => pp.FechaActualizacion)
                .Select(pp => new { pp.Precio, pp.EsPrecioPorPeso, pp.ListaPrecio.Moneda })
                .FirstOrDefaultAsync();

            if (precio is not null)
            {
                producto.PrecioVigente = precio.Precio;
                producto.EsPrecioPorPeso = precio.EsPrecioPorPeso;
                producto.Moneda = precio.Moneda;
            }
        }

        producto.CodigosBarras = await _context.CodigoBarrasProducto
            .AsNoTracking()
            .Where(c => c.ProductoId == id &&
                        c.Activo &&
                        c.FechaInicioVigencia <= hoy &&
                        (c.FechaFinVigencia == null || c.FechaFinVigencia >= hoy))
            .OrderBy(c => c.CodigoBarras)
            .Select(c => new CodigoBarrasCatalogoViewModel
            {
                CodigoBarras = c.CodigoBarras,
                TipoCodigo = c.TipoCodigo,
                FechaInicioVigencia = c.FechaInicioVigencia,
                FechaFinVigencia = c.FechaFinVigencia
            })
            .ToListAsync();

        producto.Impuestos = await _context.ProductoImpuesto
            .AsNoTracking()
            .Where(pi => pi.ProductoId == id &&
                         pi.FechaInicioVigencia <= hoy &&
                         (pi.FechaFinVigencia == null || pi.FechaFinVigencia >= hoy) &&
                         pi.Impuesto.Activo &&
                         pi.Impuesto.FechaInicioVigencia <= hoy &&
                         (pi.Impuesto.FechaFinVigencia == null || pi.Impuesto.FechaFinVigencia >= hoy))
            .OrderBy(pi => pi.Impuesto.Nombre)
            .Select(pi => new ImpuestoCatalogoViewModel
            {
                CodigoImpuesto = pi.Impuesto.CodigoImpuesto,
                Nombre = pi.Impuesto.Nombre,
                TasaPorcentaje = pi.Impuesto.TasaPorcentaje,
                EsIncluidoEnPrecio = pi.EsIncluidoEnPrecio
            })
            .ToListAsync();

        var categoriasDirectas = await _context.ProductoCategoria
            .AsNoTracking()
            .Where(pc => pc.ProductoId == id)
            .OrderBy(pc => pc.CategoriaProducto.Nombre)
            .Select(pc => pc.CategoriaProducto.Nombre)
            .ToListAsync();
        producto.Categorias = categoriasDirectas
            .Append(producto.CategoriaSubcategoria)
            .Where(nombre => !string.IsNullOrWhiteSpace(nombre))
            .Select(nombre => nombre!)
            .Distinct(StringComparer.CurrentCultureIgnoreCase)
            .OrderBy(nombre => nombre)
            .ToList();

        return View(producto);
    }

    private async Task<(ListaGeneralInfo? Lista, string? Aviso)> ResolverListaGeneralAsync(DateOnly hoy)
    {
        var listas = await _context.ListaPrecio
            .AsNoTracking()
            .Where(l => l.TipoLista == "GENERAL" &&
                        l.Activa &&
                        l.VigenciaInicio <= hoy &&
                        (l.VigenciaFin == null || l.VigenciaFin >= hoy))
            .OrderBy(l => l.ListaPrecioId)
            .Select(l => new ListaGeneralInfo
            {
                ListaPrecioId = l.ListaPrecioId,
                CodigoLista = l.CodigoLista,
                Nombre = l.Nombre
            })
            .ToListAsync();

        if (listas.Count == 1)
        {
            return (listas[0], null);
        }
        if (listas.Count == 0)
        {
            return (null, "No se encontró una lista activa y vigente con TipoLista GENERAL; el precio se mostrará como no disponible.");
        }

        return (null, "Hay varias listas activas y vigentes con TipoLista GENERAL; no se seleccionó un precio para evitar mostrar un monto ambiguo.");
    }

    private async Task<List<SelectListItem>> ObtenerMarcasAsync(int? seleccionada)
    {
        var marcas = await _context.Marca
            .AsNoTracking()
            .OrderBy(m => m.Nombre)
            .Select(m => new { m.MarcaId, m.Nombre, m.Activo })
            .ToListAsync();

        return marcas.Select(m => new SelectListItem
        {
            Value = m.MarcaId.ToString(CultureInfo.InvariantCulture),
            Text = m.Activo ? m.Nombre : $"{m.Nombre} (inactiva)",
            Selected = seleccionada == m.MarcaId
        }).ToList();
    }

    private async Task<List<SelectListItem>> ObtenerCategoriasAsync(int? seleccionada)
    {
        var categorias = await _context.CategoriaProducto
            .AsNoTracking()
            .OrderBy(c => c.Nombre)
            .Select(c => new { c.CategoriaProductoId, c.Nombre, c.Activo })
            .ToListAsync();

        return categorias.Select(c => new SelectListItem
        {
            Value = c.CategoriaProductoId.ToString(CultureInfo.InvariantCulture),
            Text = c.Activo ? c.Nombre : $"{c.Nombre} (inactiva)",
            Selected = seleccionada == c.CategoriaProductoId
        }).ToList();
    }

    private async Task CargarCategoriasAsync(List<ProductoCatalogoFilaViewModel> productos, int[] ids)
    {
        var categorias = await _context.ProductoCategoria
            .AsNoTracking()
            .Where(pc => ids.Contains(pc.ProductoId))
            .OrderBy(pc => pc.CategoriaProducto.Nombre)
            .Select(pc => new { pc.ProductoId, pc.CategoriaProducto.Nombre })
            .ToListAsync();

        foreach (var producto in productos)
        {
            var nombres = categorias
                .Where(c => c.ProductoId == producto.ProductoId)
                .Select(c => c.Nombre)
                .Append(producto.CategoriaSubcategoria)
                .Where(nombre => !string.IsNullOrWhiteSpace(nombre))
                .Select(nombre => nombre!)
                .Distinct(StringComparer.CurrentCultureIgnoreCase)
                .OrderBy(nombre => nombre);
            producto.CategoriasTexto = string.Join(", ", nombres);
        }
    }

    private async Task CargarCodigosBarrasAsync(List<ProductoCatalogoFilaViewModel> productos, int[] ids, DateOnly hoy)
    {
        var codigos = await _context.CodigoBarrasProducto
            .AsNoTracking()
            .Where(c => ids.Contains(c.ProductoId) &&
                        c.Activo &&
                        c.FechaInicioVigencia <= hoy &&
                        (c.FechaFinVigencia == null || c.FechaFinVigencia >= hoy))
            .OrderBy(c => c.ProductoId)
            .ThenBy(c => c.CodigoBarras)
            .Select(c => new { c.ProductoId, c.CodigoBarras })
            .ToListAsync();

        foreach (var producto in productos)
        {
            producto.CodigosBarrasTexto = string.Join(", ", codigos
                .Where(c => c.ProductoId == producto.ProductoId)
                .Select(c => c.CodigoBarras));
        }
    }

    private async Task CargarImpuestosAsync(List<ProductoCatalogoFilaViewModel> productos, int[] ids, DateOnly hoy)
    {
        var impuestos = await _context.ProductoImpuesto
            .AsNoTracking()
            .Where(pi => ids.Contains(pi.ProductoId) &&
                         pi.FechaInicioVigencia <= hoy &&
                         (pi.FechaFinVigencia == null || pi.FechaFinVigencia >= hoy) &&
                         pi.Impuesto.Activo &&
                         pi.Impuesto.FechaInicioVigencia <= hoy &&
                         (pi.Impuesto.FechaFinVigencia == null || pi.Impuesto.FechaFinVigencia >= hoy))
            .OrderBy(pi => pi.Impuesto.Nombre)
            .Select(pi => new
            {
                pi.ProductoId,
                pi.Impuesto.Nombre,
                pi.Impuesto.TasaPorcentaje,
                pi.EsIncluidoEnPrecio
            })
            .ToListAsync();

        foreach (var producto in productos)
        {
            var etiquetas = impuestos
                .Where(i => i.ProductoId == producto.ProductoId)
                .Select(i => $"{i.Nombre} {i.TasaPorcentaje.ToString("0.##", CultureInfo.CurrentCulture)}%{(i.EsIncluidoEnPrecio ? " incluido" : " adicional")}");
            producto.ImpuestosTexto = string.Join(", ", etiquetas);
        }
    }

    private async Task CargarPreciosAsync(List<ProductoCatalogoFilaViewModel> productos, int[] ids, int listaPrecioId, DateTime ahora)
    {
        var precios = await _context.PrecioProducto
            .AsNoTracking()
            .Where(pp => ids.Contains(pp.ProductoId) &&
                         pp.ListaPrecioId == listaPrecioId &&
                         pp.Activo &&
                         pp.VigenciaInicio <= ahora &&
                         (pp.VigenciaFin == null || pp.VigenciaFin >= ahora))
            .OrderByDescending(pp => pp.VigenciaInicio)
            .ThenByDescending(pp => pp.FechaActualizacion)
            .Select(pp => new
            {
                pp.ProductoId,
                pp.Precio,
                pp.EsPrecioPorPeso,
                pp.ListaPrecio.Moneda
            })
            .ToListAsync();

        var precioPorProducto = precios
            .GroupBy(p => p.ProductoId)
            .ToDictionary(g => g.Key, g => g.First());

        foreach (var producto in productos)
        {
            if (precioPorProducto.TryGetValue(producto.ProductoId, out var precio))
            {
                producto.PrecioVigente = precio.Precio;
                producto.EsPrecioPorPeso = precio.EsPrecioPorPeso;
                producto.Moneda = precio.Moneda;
            }
        }
    }

    private sealed class ListaGeneralInfo
    {
        public int ListaPrecioId { get; set; }
        public string CodigoLista { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
    }
}
