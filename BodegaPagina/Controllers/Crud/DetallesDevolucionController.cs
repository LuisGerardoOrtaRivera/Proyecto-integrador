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
    public class DetallesDevolucionController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public DetallesDevolucionController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: DetallesDevolucion
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.DetalleDevolucion.AsNoTracking().Include(x => x.DetalleVenta).Include(x => x.Devolucion).Include(x => x.Producto);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "DetalleDevolucionId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: DetallesDevolucion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDevolucion = await _context.DetalleDevolucion.AsNoTracking()
                .Include(x => x.DetalleVenta)
                .Include(x => x.Devolucion)
                .Include(x => x.Producto)
                .FirstOrDefaultAsync(m => m.DetalleDevolucionId == id);
            if (detalleDevolucion == null)
            {
                return NotFound();
            }

            return View(detalleDevolucion);
        }

        // GET: DetallesDevolucion/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: DetallesDevolucion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DetalleDevolucionId,DevolucionId,DetalleVentaId,ProductoId,Cantidad,PrecioUnitario,ImporteImpuesto,CondicionProducto,Observaciones")] DetalleDevolucion detalleDevolucion)
        {
            ModelState.Remove("DetalleVenta");
            ModelState.Remove("Devolucion");
            ModelState.Remove("Producto");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(detalleDevolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(detalleDevolucion);
            return View(detalleDevolucion);
        }

        // GET: DetallesDevolucion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDevolucion = await _context.DetalleDevolucion.FindAsync(id);
            if (detalleDevolucion == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(detalleDevolucion);
            return View(detalleDevolucion);
        }

        // POST: DetallesDevolucion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DetalleDevolucionId,DevolucionId,DetalleVentaId,ProductoId,Cantidad,PrecioUnitario,ImporteImpuesto,CondicionProducto,Observaciones")] DetalleDevolucion detalleDevolucion)
        {
            if (id != detalleDevolucion.DetalleDevolucionId)
            {
                return NotFound();
            }

            ModelState.Remove("DetalleVenta");
            ModelState.Remove("Devolucion");
            ModelState.Remove("Producto");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalleDevolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetalleDevolucionExists(detalleDevolucion.DetalleDevolucionId))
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

            await CargarListasDesplegablesAsync(detalleDevolucion);
            return View(detalleDevolucion);
        }

        // GET: DetallesDevolucion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleDevolucion = await _context.DetalleDevolucion.AsNoTracking()
                .Include(x => x.DetalleVenta)
                .Include(x => x.Devolucion)
                .Include(x => x.Producto)
                .FirstOrDefaultAsync(m => m.DetalleDevolucionId == id);
            if (detalleDevolucion == null)
            {
                return NotFound();
            }

            return View(detalleDevolucion);
        }

        // POST: DetallesDevolucion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalleDevolucion = await _context.DetalleDevolucion.FindAsync(id);
            if (detalleDevolucion != null)
            {
                try
                {
                    _context.DetalleDevolucion.Remove(detalleDevolucion);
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

        private bool DetalleDevolucionExists(int id)
        {
            return _context.DetalleDevolucion.Any(e => e.DetalleDevolucionId == id);
        }

        private async Task CargarListasDesplegablesAsync(DetalleDevolucion? modelo = null)
        {
            ViewData["DetalleVentaId"] = await _lookup.CrearSelectListAsync("DetalleVenta", modelo?.DetalleVentaId);
            ViewData["DevolucionId"] = await _lookup.CrearSelectListAsync("Devolucion", modelo?.DevolucionId);
            ViewData["ProductoId"] = await _lookup.CrearSelectListAsync("Producto", modelo?.ProductoId);
        }
    }
}
