using System.Security.Claims;
using BodegaPagina.Data;
using BodegaPagina.Models;
using BodegaPagina.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BodegaPagina.Controllers;

[Authorize]
public sealed class OperacionController : Controller
{
    private const int TamanoPagina = 20;
    private static readonly string[] EstadosIncidenciaPermitidos =
    [
        "Abierta",
        "EnProceso",
        "Resuelta",
        "Cerrada",
        "Cancelada"
    ];

    private readonly BodegaAurreraContext _context;

    public OperacionController(BodegaAurreraContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? buscar, int? estadoPedidoId, int pagina = 1)
    {
        var estados = await _context.EstadoPedido.AsNoTracking()
            .OrderBy(e => e.OrdenVisual)
            .ThenBy(e => e.NombreEstado)
            .ToListAsync();

        var consulta = _context.Pedido.AsNoTracking();
        if (estadoPedidoId.HasValue && estadoPedidoId.Value > 0)
            consulta = consulta.Where(p => p.EstadoPedidoId == estadoPedidoId.Value);
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var termino = buscar.Trim();
            consulta = consulta.Where(p => p.NumeroPedido.Contains(termino) ||
                p.Cliente.CodigoCliente.Contains(termino) || p.Cliente.Nombres.Contains(termino) ||
                (p.Cliente.ApellidoPaterno != null && p.Cliente.ApellidoPaterno.Contains(termino)) ||
                (p.Cliente.ApellidoMaterno != null && p.Cliente.ApellidoMaterno.Contains(termino)));
        }

        var total = await consulta.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)TamanoPagina));
        pagina = Math.Clamp(pagina, 1, totalPaginas);
        var datos = await consulta
            .OrderByDescending(p => p.FechaPedido)
            .ThenByDescending(p => p.PedidoId)
            .Skip((pagina - 1) * TamanoPagina)
            .Take(TamanoPagina)
            .Select(p => new
            {
                p.PedidoId,
                p.NumeroPedido,
                p.Cliente.Nombres,
                p.Cliente.ApellidoPaterno,
                p.Cliente.ApellidoMaterno,
                p.Sucursal.Nombre,
                p.EstadoPedido.CodigoEstado,
                p.EstadoPedido.NombreEstado,
                p.EstadoPedido.EsActivo,
                p.FechaPedido,
                p.FechaProgramadaEntrega,
                p.Total,
                p.Moneda
            })
            .ToListAsync();

        var modelo = new PedidosIndexViewModel
        {
            Buscar = buscar?.Trim(),
            EstadoPedidoId = estadoPedidoId,
            Pagina = pagina,
            TotalPaginas = totalPaginas,
            TotalRegistros = total,
            EstadosPedido = estados.Select(e => new SelectListItem
            {
                Value = e.EstadoPedidoId.ToString(),
                Text = $"{e.CodigoEstado} — {e.NombreEstado}{(e.EsActivo ? string.Empty : " (inactivo)")}",
                Selected = estadoPedidoId == e.EstadoPedidoId
            }).ToList(),
            Pedidos = datos.Select(p => new PedidoFilaViewModel
            {
                PedidoId = p.PedidoId,
                NumeroPedido = p.NumeroPedido,
                Cliente = FormatearNombre(p.Nombres, p.ApellidoPaterno, p.ApellidoMaterno),
                Sucursal = p.Nombre,
                CodigoEstado = p.CodigoEstado,
                NombreEstado = p.NombreEstado,
                EstadoActivo = p.EsActivo,
                FechaPedido = p.FechaPedido,
                FechaProgramadaEntrega = p.FechaProgramadaEntrega,
                Total = p.Total,
                Moneda = p.Moneda
            }).ToArray()
        };

        return View(modelo);
    }

    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        var pedido = await _context.Pedido.AsNoTracking()
            .Include(p => p.Cliente)
            .Include(p => p.Sucursal)
            .Include(p => p.Direccion)
            .Include(p => p.EstadoPedido)
            .Include(p => p.DetallePedido)
                .ThenInclude(d => d.Producto)
            .Include(p => p.DetallePedido)
                .ThenInclude(d => d.UnidadMedida)
            .FirstOrDefaultAsync(p => p.PedidoId == id);
        if (pedido is null)
            return NotFound();

        var estadosActivos = await _context.EstadoPedido.AsNoTracking()
            .Where(e => e.EsActivo)
            .OrderBy(e => e.OrdenVisual)
            .ThenBy(e => e.NombreEstado)
            .ToListAsync();
        var opcionesEstados = new List<SelectListItem>();
        if (!pedido.EstadoPedido.EsActivo)
        {
            opcionesEstados.Add(new SelectListItem
            {
                Value = pedido.EstadoPedidoId.ToString(),
                Text = $"{pedido.EstadoPedido.CodigoEstado} — {pedido.EstadoPedido.NombreEstado} (inactivo)",
                Selected = true,
                Disabled = true
            });
        }
        opcionesEstados.AddRange(estadosActivos.Select(e => new SelectListItem
        {
            Value = e.EstadoPedidoId.ToString(),
            Text = $"{e.CodigoEstado} — {e.NombreEstado}",
            Selected = e.EstadoPedidoId == pedido.EstadoPedidoId
        }));

        var historial = await _context.HistorialEstadoPedido.AsNoTracking()
            .Where(h => h.PedidoId == id)
            .Include(h => h.EstadoPedido)
            .Include(h => h.EstadoPedidoAnterior)
            .Include(h => h.UsuarioSistema)
            .OrderByDescending(h => h.FechaCambio)
            .ThenByDescending(h => h.HistorialEstadoPedidoId)
            .ToListAsync();

        var direccion = pedido.Direccion;
        var componentesDireccion = new[]
        {
            direccion.Calle,
            direccion.NumeroExterior is null ? null : $"No. {direccion.NumeroExterior}",
            direccion.NumeroInterior is null ? null : $"Int. {direccion.NumeroInterior}"
        }.Where(x => !string.IsNullOrWhiteSpace(x));

        var modelo = new PedidoDetalleViewModel
        {
            PedidoId = pedido.PedidoId,
            NumeroPedido = pedido.NumeroPedido,
            Cliente = FormatearNombre(pedido.Cliente.Nombres, pedido.Cliente.ApellidoPaterno, pedido.Cliente.ApellidoMaterno),
            CodigoCliente = pedido.Cliente.CodigoCliente,
            Sucursal = $"{pedido.Sucursal.CodigoSucursal} — {pedido.Sucursal.Nombre}",
            DireccionEntrega = string.Join(", ", componentesDireccion),
            CodigoEstado = pedido.EstadoPedido.CodigoEstado,
            NombreEstado = pedido.EstadoPedido.NombreEstado,
            EstadoActualActivo = pedido.EstadoPedido.EsActivo,
            FechaPedido = pedido.FechaPedido,
            FechaProgramadaEntrega = pedido.FechaProgramadaEntrega,
            CanalPedido = pedido.CanalPedido,
            Moneda = pedido.Moneda,
            Subtotal = pedido.Subtotal,
            DescuentoTotal = pedido.DescuentoTotal,
            ImpuestoTotal = pedido.ImpuestoTotal,
            Total = pedido.Total,
            Observaciones = pedido.Observaciones,
            EstadoDestinoId = pedido.EstadoPedido.EsActivo
                ? pedido.EstadoPedidoId
                : estadosActivos.FirstOrDefault()?.EstadoPedidoId ?? 0,
            EstadosDisponibles = opcionesEstados,
            Detalles = pedido.DetallePedido.OrderBy(d => d.NumeroLinea).Select(d => new PedidoLineaViewModel
            {
                NumeroLinea = d.NumeroLinea,
                Sku = d.Producto.Sku,
                Producto = d.Producto.Nombre,
                Cantidad = d.Cantidad,
                Unidad = d.UnidadMedida.Abreviatura,
                PrecioUnitario = d.PrecioUnitario,
                DescuentoImporte = d.DescuentoImporte,
                ImpuestoImporte = d.ImpuestoImporte,
                TotalLinea = d.TotalLinea
            }).ToArray(),
            Historial = historial.Select(h => new PedidoHistorialFilaViewModel
            {
                FechaCambio = h.FechaCambio,
                EstadoAnterior = h.EstadoPedidoAnterior?.NombreEstado ?? "Registro inicial",
                EstadoNuevo = h.EstadoPedido.NombreEstado,
                Usuario = h.UsuarioSistema?.NombreUsuario ?? "Sistema",
                Comentario = h.Comentario
            }).ToArray()
        };

        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstadoPedido(int id, int estadoDestinoId, string? comentarioCambio)
    {
        var actorId = ObtenerUsuarioActualId();
        if (actorId is null)
            return Forbid();

        if (comentarioCambio?.Length > 500)
        {
            TempData["MensajeError"] = "El comentario no puede exceder 500 caracteres.";
            return RedirectToAction(nameof(Detalle), new { id });
        }

        var pedido = await _context.Pedido.FirstOrDefaultAsync(p => p.PedidoId == id);
        if (pedido is null)
            return NotFound();

        var estadoDestino = await _context.EstadoPedido.AsNoTracking()
            .FirstOrDefaultAsync(e => e.EstadoPedidoId == estadoDestinoId && e.EsActivo);
        if (estadoDestino is null)
        {
            TempData["MensajeError"] = "El estado seleccionado no existe o está inactivo.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        if (pedido.EstadoPedidoId == estadoDestino.EstadoPedidoId)
        {
            TempData["MensajeError"] = "Selecciona un estado distinto al estado actual.";
            return RedirectToAction(nameof(Detalle), new { id });
        }

        var estadoAnteriorId = pedido.EstadoPedidoId;
        var comentario = string.IsNullOrWhiteSpace(comentarioCambio) ? null : comentarioCambio.Trim();
        pedido.EstadoPedidoId = estadoDestino.EstadoPedidoId;
        _context.HistorialEstadoPedido.Add(new HistorialEstadoPedido
        {
            PedidoId = pedido.PedidoId,
            EstadoPedidoAnteriorId = estadoAnteriorId,
            EstadoPedidoId = estadoDestino.EstadoPedidoId,
            FechaCambio = DateTime.UtcNow,
            UsuarioSistemaId = actorId.Value,
            Comentario = comentario
        });

        await _context.SaveChangesAsync();
        TempData["MensajeExito"] = $"El pedido {pedido.NumeroPedido} cambió a {estadoDestino.NombreEstado} y se registró en el historial.";
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Incidencias(string? buscar, string? estado, int pagina = 1)
    {
        if (!string.IsNullOrWhiteSpace(estado) && !EstadosIncidenciaPermitidos.Contains(estado, StringComparer.Ordinal))
            estado = null;

        var consulta = _context.Incidencia.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(estado))
            consulta = consulta.Where(i => i.Estado == estado);
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var termino = buscar.Trim();
            consulta = consulta.Where(i => i.Asunto.Contains(termino) || i.Descripcion.Contains(termino) ||
                i.TipoIncidencia.NombreTipoIncidencia.Contains(termino) ||
                (i.Pedido != null && i.Pedido.NumeroPedido.Contains(termino)));
        }

        var total = await consulta.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(total / (double)TamanoPagina));
        pagina = Math.Clamp(pagina, 1, totalPaginas);
        var datos = await consulta
            .OrderByDescending(i => i.FechaReporte)
            .ThenByDescending(i => i.IncidenciaId)
            .Skip((pagina - 1) * TamanoPagina)
            .Take(TamanoPagina)
            .Select(i => new
            {
                i.IncidenciaId,
                i.Estado,
                i.Asunto,
                i.Prioridad,
                i.FechaReporte,
                i.FechaLimiteResolucion,
                Tipo = i.TipoIncidencia.NombreTipoIncidencia,
                Reporta = i.UsuarioReporta.NombreUsuario,
                Asignado = i.UsuarioAsignado != null ? i.UsuarioAsignado.NombreUsuario : null,
                Sucursal = i.Sucursal != null ? i.Sucursal.Nombre : null,
                NumeroPedido = i.Pedido != null ? i.Pedido.NumeroPedido : null
            })
            .ToListAsync();

        var modelo = new IncidenciasIndexViewModel
        {
            Buscar = buscar?.Trim(),
            Estado = estado,
            Pagina = pagina,
            TotalPaginas = totalPaginas,
            TotalRegistros = total,
            Estados = EstadosIncidenciaPermitidos.Select(e => new SelectListItem
            {
                Value = e,
                Text = e,
                Selected = string.Equals(estado, e, StringComparison.Ordinal)
            }).ToList(),
            Incidencias = datos.Select(i => new IncidenciaFilaViewModel
            {
                IncidenciaId = i.IncidenciaId,
                Tipo = i.Tipo,
                Asunto = i.Asunto,
                Estado = i.Estado,
                Prioridad = i.Prioridad,
                FechaReporte = i.FechaReporte,
                FechaLimiteResolucion = i.FechaLimiteResolucion,
                Reporta = i.Reporta,
                Asignado = i.Asignado,
                Sucursal = i.Sucursal,
                NumeroPedido = i.NumeroPedido
            }).ToArray()
        };

        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstadoIncidencia(int id, string nuevoEstado, string? buscar, string? estadoFiltro, int pagina = 1)
    {
        if (string.IsNullOrWhiteSpace(nuevoEstado) || !EstadosIncidenciaPermitidos.Contains(nuevoEstado, StringComparer.Ordinal))
        {
            TempData["MensajeError"] = "El estado seleccionado no está permitido por el esquema de la base de datos.";
            return RedirectToAction(nameof(Incidencias), new { buscar, estado = estadoFiltro, pagina });
        }

        var incidencia = await _context.Incidencia.FirstOrDefaultAsync(i => i.IncidenciaId == id);
        if (incidencia is null)
            return NotFound();

        if (string.Equals(incidencia.Estado, nuevoEstado, StringComparison.Ordinal))
        {
            TempData["MensajeError"] = "La incidencia ya tiene ese estado.";
        }
        else
        {
            incidencia.Estado = nuevoEstado;
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = $"La incidencia #{incidencia.IncidenciaId} cambió a {nuevoEstado}.";
        }

        return RedirectToAction(nameof(Incidencias), new { buscar, estado = estadoFiltro, pagina });
    }

    private int? ObtenerUsuarioActualId()
    {
        var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out var id) ? id : null;
    }

    private static string FormatearNombre(string nombres, string? apellidoPaterno, string? apellidoMaterno) =>
        string.Join(" ", new[] { nombres, apellidoPaterno, apellidoMaterno }
            .Where(x => !string.IsNullOrWhiteSpace(x)));
}
