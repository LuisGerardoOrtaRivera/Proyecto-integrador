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
    public class DetallesSolicitudReabastecimientoController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public DetallesSolicitudReabastecimientoController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: DetallesSolicitudReabastecimiento
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.DetalleSolicitudReabastecimiento.AsNoTracking().Include(x => x.DetalleOrdenCompra).Include(x => x.Producto).Include(x => x.SolicitudReabastecimiento);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "DetalleSolicitudReabastecimientoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: DetallesSolicitudReabastecimiento/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleSolicitudReabastecimiento = await _context.DetalleSolicitudReabastecimiento.AsNoTracking()
                .Include(x => x.DetalleOrdenCompra)
                .Include(x => x.Producto)
                .Include(x => x.SolicitudReabastecimiento)
                .FirstOrDefaultAsync(m => m.DetalleSolicitudReabastecimientoId == id);
            if (detalleSolicitudReabastecimiento == null)
            {
                return NotFound();
            }

            return View(detalleSolicitudReabastecimiento);
        }

        // GET: DetallesSolicitudReabastecimiento/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: DetallesSolicitudReabastecimiento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DetalleSolicitudReabastecimientoId,SolicitudReabastecimientoId,ProductoId,CantidadSolicitada,CantidadAprobada,CantidadRecibida,DetalleOrdenCompraId,Observaciones")] DetalleSolicitudReabastecimiento detalleSolicitudReabastecimiento)
        {
            ModelState.Remove("DetalleOrdenCompra");
            ModelState.Remove("Producto");
            ModelState.Remove("SolicitudReabastecimiento");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(detalleSolicitudReabastecimiento);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(detalleSolicitudReabastecimiento);
            return View(detalleSolicitudReabastecimiento);
        }

        // GET: DetallesSolicitudReabastecimiento/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleSolicitudReabastecimiento = await _context.DetalleSolicitudReabastecimiento.FindAsync(id);
            if (detalleSolicitudReabastecimiento == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(detalleSolicitudReabastecimiento);
            return View(detalleSolicitudReabastecimiento);
        }

        // POST: DetallesSolicitudReabastecimiento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DetalleSolicitudReabastecimientoId,SolicitudReabastecimientoId,ProductoId,CantidadSolicitada,CantidadAprobada,CantidadRecibida,DetalleOrdenCompraId,Observaciones")] DetalleSolicitudReabastecimiento detalleSolicitudReabastecimiento)
        {
            if (id != detalleSolicitudReabastecimiento.DetalleSolicitudReabastecimientoId)
            {
                return NotFound();
            }

            ModelState.Remove("DetalleOrdenCompra");
            ModelState.Remove("Producto");
            ModelState.Remove("SolicitudReabastecimiento");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalleSolicitudReabastecimiento);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetalleSolicitudReabastecimientoExists(detalleSolicitudReabastecimiento.DetalleSolicitudReabastecimientoId))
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

            await CargarListasDesplegablesAsync(detalleSolicitudReabastecimiento);
            return View(detalleSolicitudReabastecimiento);
        }

        // GET: DetallesSolicitudReabastecimiento/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleSolicitudReabastecimiento = await _context.DetalleSolicitudReabastecimiento.AsNoTracking()
                .Include(x => x.DetalleOrdenCompra)
                .Include(x => x.Producto)
                .Include(x => x.SolicitudReabastecimiento)
                .FirstOrDefaultAsync(m => m.DetalleSolicitudReabastecimientoId == id);
            if (detalleSolicitudReabastecimiento == null)
            {
                return NotFound();
            }

            return View(detalleSolicitudReabastecimiento);
        }

        // POST: DetallesSolicitudReabastecimiento/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalleSolicitudReabastecimiento = await _context.DetalleSolicitudReabastecimiento.FindAsync(id);
            if (detalleSolicitudReabastecimiento != null)
            {
                try
                {
                    _context.DetalleSolicitudReabastecimiento.Remove(detalleSolicitudReabastecimiento);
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

        private bool DetalleSolicitudReabastecimientoExists(int id)
        {
            return _context.DetalleSolicitudReabastecimiento.Any(e => e.DetalleSolicitudReabastecimientoId == id);
        }

        private async Task CargarListasDesplegablesAsync(DetalleSolicitudReabastecimiento? modelo = null)
        {
            ViewData["DetalleOrdenCompraId"] = await _lookup.CrearSelectListAsync("DetalleOrdenCompra", modelo?.DetalleOrdenCompraId);
            ViewData["ProductoId"] = await _lookup.CrearSelectListAsync("Producto", modelo?.ProductoId);
            ViewData["SolicitudReabastecimientoId"] = await _lookup.CrearSelectListAsync("SolicitudReabastecimiento", modelo?.SolicitudReabastecimientoId);
        }
    }
}
