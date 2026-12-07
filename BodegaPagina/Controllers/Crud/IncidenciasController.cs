using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BodegaPagina.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BodegaPagina.Data;
using BodegaPagina.Models;

namespace BodegaPagina.Controllers_Crud
{
    [Authorize(Roles = "ADMIN")]
    public class IncidenciasController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public IncidenciasController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: Incidencias
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.Incidencia.AsNoTracking().Include(x => x.Almacen).Include(x => x.CampanaPromocional).Include(x => x.CerradoPorUsuarioSistema).Include(x => x.Devolucion).Include(x => x.Entrega).Include(x => x.Factura).Include(x => x.MovimientoInventario).Include(x => x.OrdenCompra).Include(x => x.PagoVenta).Include(x => x.Pedido).Include(x => x.RecepcionCompra).Include(x => x.Reembolso).Include(x => x.Sucursal).Include(x => x.TipoIncidencia).Include(x => x.UsuarioAsignado).Include(x => x.UsuarioReporta).Include(x => x.Venta);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "IncidenciaId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: Incidencias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var incidencia = await _context.Incidencia.AsNoTracking()
                .Include(x => x.Almacen)
                .Include(x => x.CampanaPromocional)
                .Include(x => x.CerradoPorUsuarioSistema)
                .Include(x => x.Devolucion)
                .Include(x => x.Entrega)
                .Include(x => x.Factura)
                .Include(x => x.MovimientoInventario)
                .Include(x => x.OrdenCompra)
                .Include(x => x.PagoVenta)
                .Include(x => x.Pedido)
                .Include(x => x.RecepcionCompra)
                .Include(x => x.Reembolso)
                .Include(x => x.Sucursal)
                .Include(x => x.TipoIncidencia)
                .Include(x => x.UsuarioAsignado)
                .Include(x => x.UsuarioReporta)
                .Include(x => x.Venta)
                .FirstOrDefaultAsync(m => m.IncidenciaId == id);
            if (incidencia == null)
            {
                return NotFound();
            }

            return View(incidencia);
        }

        // GET: Incidencias/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: Incidencias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IncidenciaId,TipoIncidenciaId,UsuarioReportaId,UsuarioAsignadoId,SucursalId,Estado,Prioridad,Asunto,Descripcion,FechaReporte,FechaLimiteResolucion,FechaResolucion,Resolucion,CerradoPorUsuarioSistemaId,OrdenCompraId,RecepcionCompraId,AlmacenId,MovimientoInventarioId,VentaId,PagoVentaId,FacturaId,PedidoId,EntregaId,DevolucionId,ReembolsoId,CampanaPromocionalId")] Incidencia incidencia)
        {
            ModelState.Remove("Almacen");
            ModelState.Remove("CampanaPromocional");
            ModelState.Remove("CerradoPorUsuarioSistema");
            ModelState.Remove("Devolucion");
            ModelState.Remove("Entrega");
            ModelState.Remove("Factura");
            ModelState.Remove("MovimientoInventario");
            ModelState.Remove("OrdenCompra");
            ModelState.Remove("PagoVenta");
            ModelState.Remove("Pedido");
            ModelState.Remove("RecepcionCompra");
            ModelState.Remove("Reembolso");
            ModelState.Remove("Sucursal");
            ModelState.Remove("TipoIncidencia");
            ModelState.Remove("UsuarioAsignado");
            ModelState.Remove("UsuarioReporta");
            ModelState.Remove("Venta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(incidencia);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(incidencia);
            return View(incidencia);
        }

        // GET: Incidencias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var incidencia = await _context.Incidencia.FindAsync(id);
            if (incidencia == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(incidencia);
            return View(incidencia);
        }

        // POST: Incidencias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IncidenciaId,TipoIncidenciaId,UsuarioReportaId,UsuarioAsignadoId,SucursalId,Estado,Prioridad,Asunto,Descripcion,FechaReporte,FechaLimiteResolucion,FechaResolucion,Resolucion,CerradoPorUsuarioSistemaId,OrdenCompraId,RecepcionCompraId,AlmacenId,MovimientoInventarioId,VentaId,PagoVentaId,FacturaId,PedidoId,EntregaId,DevolucionId,ReembolsoId,CampanaPromocionalId")] Incidencia incidencia)
        {
            if (id != incidencia.IncidenciaId)
            {
                return NotFound();
            }

            ModelState.Remove("Almacen");
            ModelState.Remove("CampanaPromocional");
            ModelState.Remove("CerradoPorUsuarioSistema");
            ModelState.Remove("Devolucion");
            ModelState.Remove("Entrega");
            ModelState.Remove("Factura");
            ModelState.Remove("MovimientoInventario");
            ModelState.Remove("OrdenCompra");
            ModelState.Remove("PagoVenta");
            ModelState.Remove("Pedido");
            ModelState.Remove("RecepcionCompra");
            ModelState.Remove("Reembolso");
            ModelState.Remove("Sucursal");
            ModelState.Remove("TipoIncidencia");
            ModelState.Remove("UsuarioAsignado");
            ModelState.Remove("UsuarioReporta");
            ModelState.Remove("Venta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(incidencia);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IncidenciaExists(incidencia.IncidenciaId))
                    {
                        return NotFound();
                    }
                    throw;
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo actualizar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(incidencia);
            return View(incidencia);
        }

        // GET: Incidencias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var incidencia = await _context.Incidencia.AsNoTracking()
                .Include(x => x.Almacen)
                .Include(x => x.CampanaPromocional)
                .Include(x => x.CerradoPorUsuarioSistema)
                .Include(x => x.Devolucion)
                .Include(x => x.Entrega)
                .Include(x => x.Factura)
                .Include(x => x.MovimientoInventario)
                .Include(x => x.OrdenCompra)
                .Include(x => x.PagoVenta)
                .Include(x => x.Pedido)
                .Include(x => x.RecepcionCompra)
                .Include(x => x.Reembolso)
                .Include(x => x.Sucursal)
                .Include(x => x.TipoIncidencia)
                .Include(x => x.UsuarioAsignado)
                .Include(x => x.UsuarioReporta)
                .Include(x => x.Venta)
                .FirstOrDefaultAsync(m => m.IncidenciaId == id);
            if (incidencia == null)
            {
                return NotFound();
            }

            return View(incidencia);
        }

        // POST: Incidencias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var incidencia = await _context.Incidencia.FindAsync(id);
            if (incidencia != null)
            {
                try
                {
                    _context.Incidencia.Remove(incidencia);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro eliminado correctamente.";
                }
                catch (DbUpdateException)
                {
                    TempData["MensajeError"] = "No se puede eliminar este registro porque está siendo utilizado por otros datos del sistema.";
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool IncidenciaExists(int id)
        {
            return _context.Incidencia.Any(e => e.IncidenciaId == id);
        }

        private async Task CargarListasDesplegablesAsync(Incidencia? modelo = null)
        {
            ViewData["AlmacenId"] = await _lookup.CrearSelectListAsync("Almacen", modelo?.AlmacenId);
            ViewData["CampanaPromocionalId"] = await _lookup.CrearSelectListAsync("CampanaPromocional", modelo?.CampanaPromocionalId);
            ViewData["CerradoPorUsuarioSistemaId"] = await _lookup.CrearSelectListAsync("UsuarioSistema", modelo?.CerradoPorUsuarioSistemaId);
            ViewData["DevolucionId"] = await _lookup.CrearSelectListAsync("Devolucion", modelo?.DevolucionId);
            ViewData["EntregaId"] = await _lookup.CrearSelectListAsync("Entrega", modelo?.EntregaId);
            ViewData["FacturaId"] = await _lookup.CrearSelectListAsync("Factura", modelo?.FacturaId);
            ViewData["MovimientoInventarioId"] = await _lookup.CrearSelectListAsync("MovimientoInventario", modelo?.MovimientoInventarioId);
            ViewData["OrdenCompraId"] = await _lookup.CrearSelectListAsync("OrdenCompra", modelo?.OrdenCompraId);
            ViewData["PagoVentaId"] = await _lookup.CrearSelectListAsync("PagoVenta", modelo?.PagoVentaId);
            ViewData["PedidoId"] = await _lookup.CrearSelectListAsync("Pedido", modelo?.PedidoId);
            ViewData["RecepcionCompraId"] = await _lookup.CrearSelectListAsync("RecepcionCompra", modelo?.RecepcionCompraId);
            ViewData["ReembolsoId"] = await _lookup.CrearSelectListAsync("Reembolso", modelo?.ReembolsoId);
            ViewData["SucursalId"] = await _lookup.CrearSelectListAsync("Sucursal", modelo?.SucursalId);
            ViewData["TipoIncidenciaId"] = await _lookup.CrearSelectListAsync("TipoIncidencia", modelo?.TipoIncidenciaId);
            ViewData["UsuarioAsignadoId"] = await _lookup.CrearSelectListAsync("UsuarioSistema", modelo?.UsuarioAsignadoId);
            ViewData["UsuarioReportaId"] = await _lookup.CrearSelectListAsync("UsuarioSistema", modelo?.UsuarioReportaId);
            ViewData["VentaId"] = await _lookup.CrearSelectListAsync("Venta", modelo?.VentaId);
        }
    }
}
