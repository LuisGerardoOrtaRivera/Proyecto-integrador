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
    public class MovimientosInventarioController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public MovimientosInventarioController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: MovimientosInventario
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.MovimientoInventario.AsNoTracking().Include(x => x.Almacen).Include(x => x.ConteoInventarioNavigation).Include(x => x.DetalleDevolucion).Include(x => x.DetallePedido).Include(x => x.DetalleRecepcion).Include(x => x.DetalleSolicitudReabastecimiento).Include(x => x.DetalleVenta).Include(x => x.Producto).Include(x => x.UsuarioSistema);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "MovimientoInventarioId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: MovimientosInventario/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoInventario = await _context.MovimientoInventario.AsNoTracking()
                .Include(x => x.Almacen)
                .Include(x => x.ConteoInventarioNavigation)
                .Include(x => x.DetalleDevolucion)
                .Include(x => x.DetallePedido)
                .Include(x => x.DetalleRecepcion)
                .Include(x => x.DetalleSolicitudReabastecimiento)
                .Include(x => x.DetalleVenta)
                .Include(x => x.Producto)
                .Include(x => x.UsuarioSistema)
                .FirstOrDefaultAsync(m => m.MovimientoInventarioId == id);
            if (movimientoInventario == null)
            {
                return NotFound();
            }

            return View(movimientoInventario);
        }

        // GET: MovimientosInventario/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: MovimientosInventario/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MovimientoInventarioId,AlmacenId,ProductoId,TipoMovimiento,Cantidad,ExistenciaAnterior,ExistenciaPosterior,FechaMovimiento,UsuarioSistemaId,DetalleRecepcionId,DetalleVentaId,DetallePedidoId,DetalleDevolucionId,DetalleSolicitudReabastecimientoId,ConteoInventarioId,TransferenciaId,Motivo")] MovimientoInventario movimientoInventario)
        {
            ModelState.Remove("Almacen");
            ModelState.Remove("ConteoInventarioNavigation");
            ModelState.Remove("DetalleDevolucion");
            ModelState.Remove("DetallePedido");
            ModelState.Remove("DetalleRecepcion");
            ModelState.Remove("DetalleSolicitudReabastecimiento");
            ModelState.Remove("DetalleVenta");
            ModelState.Remove("Producto");
            ModelState.Remove("UsuarioSistema");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(movimientoInventario);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(movimientoInventario);
            return View(movimientoInventario);
        }

        // GET: MovimientosInventario/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoInventario = await _context.MovimientoInventario.FindAsync(id);
            if (movimientoInventario == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(movimientoInventario);
            return View(movimientoInventario);
        }

        // POST: MovimientosInventario/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MovimientoInventarioId,AlmacenId,ProductoId,TipoMovimiento,Cantidad,ExistenciaAnterior,ExistenciaPosterior,FechaMovimiento,UsuarioSistemaId,DetalleRecepcionId,DetalleVentaId,DetallePedidoId,DetalleDevolucionId,DetalleSolicitudReabastecimientoId,ConteoInventarioId,TransferenciaId,Motivo")] MovimientoInventario movimientoInventario)
        {
            if (id != movimientoInventario.MovimientoInventarioId)
            {
                return NotFound();
            }

            ModelState.Remove("Almacen");
            ModelState.Remove("ConteoInventarioNavigation");
            ModelState.Remove("DetalleDevolucion");
            ModelState.Remove("DetallePedido");
            ModelState.Remove("DetalleRecepcion");
            ModelState.Remove("DetalleSolicitudReabastecimiento");
            ModelState.Remove("DetalleVenta");
            ModelState.Remove("Producto");
            ModelState.Remove("UsuarioSistema");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movimientoInventario);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovimientoInventarioExists(movimientoInventario.MovimientoInventarioId))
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

            await CargarListasDesplegablesAsync(movimientoInventario);
            return View(movimientoInventario);
        }

        // GET: MovimientosInventario/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoInventario = await _context.MovimientoInventario.AsNoTracking()
                .Include(x => x.Almacen)
                .Include(x => x.ConteoInventarioNavigation)
                .Include(x => x.DetalleDevolucion)
                .Include(x => x.DetallePedido)
                .Include(x => x.DetalleRecepcion)
                .Include(x => x.DetalleSolicitudReabastecimiento)
                .Include(x => x.DetalleVenta)
                .Include(x => x.Producto)
                .Include(x => x.UsuarioSistema)
                .FirstOrDefaultAsync(m => m.MovimientoInventarioId == id);
            if (movimientoInventario == null)
            {
                return NotFound();
            }

            return View(movimientoInventario);
        }

        // POST: MovimientosInventario/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movimientoInventario = await _context.MovimientoInventario.FindAsync(id);
            if (movimientoInventario != null)
            {
                try
                {
                    _context.MovimientoInventario.Remove(movimientoInventario);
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

        private bool MovimientoInventarioExists(int id)
        {
            return _context.MovimientoInventario.Any(e => e.MovimientoInventarioId == id);
        }

        private async Task CargarListasDesplegablesAsync(MovimientoInventario? modelo = null)
        {
            ViewData["AlmacenId"] = await _lookup.CrearSelectListAsync("Almacen", modelo?.AlmacenId);
            ViewData["ConteoInventarioId"] = await _lookup.CrearSelectListAsync("ConteoInventario", modelo?.ConteoInventarioId);
            ViewData["DetalleDevolucionId"] = await _lookup.CrearSelectListAsync("DetalleDevolucion", modelo?.DetalleDevolucionId);
            ViewData["DetallePedidoId"] = await _lookup.CrearSelectListAsync("DetallePedido", modelo?.DetallePedidoId);
            ViewData["DetalleRecepcionId"] = await _lookup.CrearSelectListAsync("DetalleRecepcion", modelo?.DetalleRecepcionId);
            ViewData["DetalleSolicitudReabastecimientoId"] = await _lookup.CrearSelectListAsync("DetalleSolicitudReabastecimiento", modelo?.DetalleSolicitudReabastecimientoId);
            ViewData["DetalleVentaId"] = await _lookup.CrearSelectListAsync("DetalleVenta", modelo?.DetalleVentaId);
            ViewData["ProductoId"] = await _lookup.CrearSelectListAsync("Producto", modelo?.ProductoId);
            ViewData["UsuarioSistemaId"] = await _lookup.CrearSelectListAsync("UsuarioSistema", modelo?.UsuarioSistemaId);
        }
    }
}
