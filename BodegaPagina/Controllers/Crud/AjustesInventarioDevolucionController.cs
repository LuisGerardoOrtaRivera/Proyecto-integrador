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
    public class AjustesInventarioDevolucionController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public AjustesInventarioDevolucionController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: AjustesInventarioDevolucion
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.AjusteInventarioDevolucion.AsNoTracking().Include(x => x.Almacen).Include(x => x.DetalleDevolucion).Include(x => x.MovimientoInventario).Include(x => x.Producto);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "AjusteInventarioDevolucionId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: AjustesInventarioDevolucion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ajusteInventarioDevolucion = await _context.AjusteInventarioDevolucion.AsNoTracking()
                .Include(x => x.Almacen)
                .Include(x => x.DetalleDevolucion)
                .Include(x => x.MovimientoInventario)
                .Include(x => x.Producto)
                .FirstOrDefaultAsync(m => m.AjusteInventarioDevolucionId == id);
            if (ajusteInventarioDevolucion == null)
            {
                return NotFound();
            }

            return View(ajusteInventarioDevolucion);
        }

        // GET: AjustesInventarioDevolucion/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: AjustesInventarioDevolucion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AjusteInventarioDevolucionId,DetalleDevolucionId,ProductoId,AlmacenId,MovimientoInventarioId,TipoAjuste,Cantidad,CostoUnitario,FechaAjuste,Observaciones")] AjusteInventarioDevolucion ajusteInventarioDevolucion)
        {
            ModelState.Remove("Almacen");
            ModelState.Remove("DetalleDevolucion");
            ModelState.Remove("MovimientoInventario");
            ModelState.Remove("Producto");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(ajusteInventarioDevolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(ajusteInventarioDevolucion);
            return View(ajusteInventarioDevolucion);
        }

        // GET: AjustesInventarioDevolucion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ajusteInventarioDevolucion = await _context.AjusteInventarioDevolucion.FindAsync(id);
            if (ajusteInventarioDevolucion == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(ajusteInventarioDevolucion);
            return View(ajusteInventarioDevolucion);
        }

        // POST: AjustesInventarioDevolucion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AjusteInventarioDevolucionId,DetalleDevolucionId,ProductoId,AlmacenId,MovimientoInventarioId,TipoAjuste,Cantidad,CostoUnitario,FechaAjuste,Observaciones")] AjusteInventarioDevolucion ajusteInventarioDevolucion)
        {
            if (id != ajusteInventarioDevolucion.AjusteInventarioDevolucionId)
            {
                return NotFound();
            }

            ModelState.Remove("Almacen");
            ModelState.Remove("DetalleDevolucion");
            ModelState.Remove("MovimientoInventario");
            ModelState.Remove("Producto");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ajusteInventarioDevolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AjusteInventarioDevolucionExists(ajusteInventarioDevolucion.AjusteInventarioDevolucionId))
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

            await CargarListasDesplegablesAsync(ajusteInventarioDevolucion);
            return View(ajusteInventarioDevolucion);
        }

        // GET: AjustesInventarioDevolucion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ajusteInventarioDevolucion = await _context.AjusteInventarioDevolucion.AsNoTracking()
                .Include(x => x.Almacen)
                .Include(x => x.DetalleDevolucion)
                .Include(x => x.MovimientoInventario)
                .Include(x => x.Producto)
                .FirstOrDefaultAsync(m => m.AjusteInventarioDevolucionId == id);
            if (ajusteInventarioDevolucion == null)
            {
                return NotFound();
            }

            return View(ajusteInventarioDevolucion);
        }

        // POST: AjustesInventarioDevolucion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ajusteInventarioDevolucion = await _context.AjusteInventarioDevolucion.FindAsync(id);
            if (ajusteInventarioDevolucion != null)
            {
                try
                {
                    _context.AjusteInventarioDevolucion.Remove(ajusteInventarioDevolucion);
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

        private bool AjusteInventarioDevolucionExists(int id)
        {
            return _context.AjusteInventarioDevolucion.Any(e => e.AjusteInventarioDevolucionId == id);
        }

        private async Task CargarListasDesplegablesAsync(AjusteInventarioDevolucion? modelo = null)
        {
            ViewData["AlmacenId"] = await _lookup.CrearSelectListAsync("Almacen", modelo?.AlmacenId);
            ViewData["DetalleDevolucionId"] = await _lookup.CrearSelectListAsync("DetalleDevolucion", modelo?.DetalleDevolucionId);
            ViewData["MovimientoInventarioId"] = await _lookup.CrearSelectListAsync("MovimientoInventario", modelo?.MovimientoInventarioId);
            ViewData["ProductoId"] = await _lookup.CrearSelectListAsync("Producto", modelo?.ProductoId);
        }
    }
}
