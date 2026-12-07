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
    public class HistorialPreciosController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public HistorialPreciosController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: HistorialPrecios
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.HistorialPrecio.AsNoTracking().Include(x => x.Empleado).Include(x => x.PrecioProducto);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "HistorialPrecioId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: HistorialPrecios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historialPrecio = await _context.HistorialPrecio.AsNoTracking()
                .Include(x => x.Empleado)
                .Include(x => x.PrecioProducto)
                .FirstOrDefaultAsync(m => m.HistorialPrecioId == id);
            if (historialPrecio == null)
            {
                return NotFound();
            }

            return View(historialPrecio);
        }

        // GET: HistorialPrecios/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: HistorialPrecios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("HistorialPrecioId,PrecioProductoId,PrecioAnterior,PrecioNuevo,FechaEfectiva,FechaRegistro,Motivo,EmpleadoId")] HistorialPrecio historialPrecio)
        {
            ModelState.Remove("Empleado");
            ModelState.Remove("PrecioProducto");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(historialPrecio);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(historialPrecio);
            return View(historialPrecio);
        }

        // GET: HistorialPrecios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historialPrecio = await _context.HistorialPrecio.FindAsync(id);
            if (historialPrecio == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(historialPrecio);
            return View(historialPrecio);
        }

        // POST: HistorialPrecios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("HistorialPrecioId,PrecioProductoId,PrecioAnterior,PrecioNuevo,FechaEfectiva,FechaRegistro,Motivo,EmpleadoId")] HistorialPrecio historialPrecio)
        {
            if (id != historialPrecio.HistorialPrecioId)
            {
                return NotFound();
            }

            ModelState.Remove("Empleado");
            ModelState.Remove("PrecioProducto");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(historialPrecio);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HistorialPrecioExists(historialPrecio.HistorialPrecioId))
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

            await CargarListasDesplegablesAsync(historialPrecio);
            return View(historialPrecio);
        }

        // GET: HistorialPrecios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historialPrecio = await _context.HistorialPrecio.AsNoTracking()
                .Include(x => x.Empleado)
                .Include(x => x.PrecioProducto)
                .FirstOrDefaultAsync(m => m.HistorialPrecioId == id);
            if (historialPrecio == null)
            {
                return NotFound();
            }

            return View(historialPrecio);
        }

        // POST: HistorialPrecios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var historialPrecio = await _context.HistorialPrecio.FindAsync(id);
            if (historialPrecio != null)
            {
                try
                {
                    _context.HistorialPrecio.Remove(historialPrecio);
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

        private bool HistorialPrecioExists(int id)
        {
            return _context.HistorialPrecio.Any(e => e.HistorialPrecioId == id);
        }

        private async Task CargarListasDesplegablesAsync(HistorialPrecio? modelo = null)
        {
            ViewData["EmpleadoId"] = await _lookup.CrearSelectListAsync("Empleado", modelo?.EmpleadoId);
            ViewData["PrecioProductoId"] = await _lookup.CrearSelectListAsync("PrecioProducto", modelo?.PrecioProductoId);
        }
    }
}
