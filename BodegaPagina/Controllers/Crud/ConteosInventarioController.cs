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
    public class ConteosInventarioController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ConteosInventarioController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: ConteosInventario
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.ConteoInventario.AsNoTracking().Include(x => x.ContadoPorEmpleado).Include(x => x.Inventario).Include(x => x.MovimientoInventario);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ConteoInventarioId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: ConteosInventario/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var conteoInventario = await _context.ConteoInventario.AsNoTracking()
                .Include(x => x.ContadoPorEmpleado)
                .Include(x => x.Inventario)
                .Include(x => x.MovimientoInventario)
                .FirstOrDefaultAsync(m => m.ConteoInventarioId == id);
            if (conteoInventario == null)
            {
                return NotFound();
            }

            return View(conteoInventario);
        }

        // GET: ConteosInventario/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: ConteosInventario/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ConteoInventarioId,InventarioId,ContadoPorEmpleadoId,NumeroConteo,FechaConteo,CantidadSistema,CantidadFisica,MovimientoInventarioId,Observaciones")] ConteoInventario conteoInventario)
        {
            ModelState.Remove("ContadoPorEmpleado");
            ModelState.Remove("Inventario");
            ModelState.Remove("MovimientoInventario");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(conteoInventario);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(conteoInventario);
            return View(conteoInventario);
        }

        // GET: ConteosInventario/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var conteoInventario = await _context.ConteoInventario.FindAsync(id);
            if (conteoInventario == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(conteoInventario);
            return View(conteoInventario);
        }

        // POST: ConteosInventario/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ConteoInventarioId,InventarioId,ContadoPorEmpleadoId,NumeroConteo,FechaConteo,CantidadSistema,CantidadFisica,MovimientoInventarioId,Observaciones")] ConteoInventario conteoInventario)
        {
            if (id != conteoInventario.ConteoInventarioId)
            {
                return NotFound();
            }

            ModelState.Remove("ContadoPorEmpleado");
            ModelState.Remove("Inventario");
            ModelState.Remove("MovimientoInventario");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(conteoInventario);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ConteoInventarioExists(conteoInventario.ConteoInventarioId))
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

            await CargarListasDesplegablesAsync(conteoInventario);
            return View(conteoInventario);
        }

        // GET: ConteosInventario/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var conteoInventario = await _context.ConteoInventario.AsNoTracking()
                .Include(x => x.ContadoPorEmpleado)
                .Include(x => x.Inventario)
                .Include(x => x.MovimientoInventario)
                .FirstOrDefaultAsync(m => m.ConteoInventarioId == id);
            if (conteoInventario == null)
            {
                return NotFound();
            }

            return View(conteoInventario);
        }

        // POST: ConteosInventario/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var conteoInventario = await _context.ConteoInventario.FindAsync(id);
            if (conteoInventario != null)
            {
                try
                {
                    _context.ConteoInventario.Remove(conteoInventario);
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

        private bool ConteoInventarioExists(int id)
        {
            return _context.ConteoInventario.Any(e => e.ConteoInventarioId == id);
        }

        private async Task CargarListasDesplegablesAsync(ConteoInventario? modelo = null)
        {
            ViewData["ContadoPorEmpleadoId"] = await _lookup.CrearSelectListAsync("Empleado", modelo?.ContadoPorEmpleadoId);
            ViewData["InventarioId"] = await _lookup.CrearSelectListAsync("Inventario", modelo?.InventarioId);
            ViewData["MovimientoInventarioId"] = await _lookup.CrearSelectListAsync("MovimientoInventario", modelo?.MovimientoInventarioId);
        }
    }
}
