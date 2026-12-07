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
    public class InspeccionesDevolucionController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public InspeccionesDevolucionController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: InspeccionesDevolucion
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.InspeccionDevolucion.AsNoTracking().Include(x => x.Devolucion).Include(x => x.Empleado);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "InspeccionDevolucionId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: InspeccionesDevolucion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inspeccionDevolucion = await _context.InspeccionDevolucion.AsNoTracking()
                .Include(x => x.Devolucion)
                .Include(x => x.Empleado)
                .FirstOrDefaultAsync(m => m.InspeccionDevolucionId == id);
            if (inspeccionDevolucion == null)
            {
                return NotFound();
            }

            return View(inspeccionDevolucion);
        }

        // GET: InspeccionesDevolucion/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: InspeccionesDevolucion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("InspeccionDevolucionId,DevolucionId,EmpleadoId,FechaInspeccion,Resultado,Observaciones")] InspeccionDevolucion inspeccionDevolucion)
        {
            ModelState.Remove("Devolucion");
            ModelState.Remove("Empleado");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(inspeccionDevolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(inspeccionDevolucion);
            return View(inspeccionDevolucion);
        }

        // GET: InspeccionesDevolucion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inspeccionDevolucion = await _context.InspeccionDevolucion.FindAsync(id);
            if (inspeccionDevolucion == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(inspeccionDevolucion);
            return View(inspeccionDevolucion);
        }

        // POST: InspeccionesDevolucion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("InspeccionDevolucionId,DevolucionId,EmpleadoId,FechaInspeccion,Resultado,Observaciones")] InspeccionDevolucion inspeccionDevolucion)
        {
            if (id != inspeccionDevolucion.InspeccionDevolucionId)
            {
                return NotFound();
            }

            ModelState.Remove("Devolucion");
            ModelState.Remove("Empleado");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(inspeccionDevolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InspeccionDevolucionExists(inspeccionDevolucion.InspeccionDevolucionId))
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

            await CargarListasDesplegablesAsync(inspeccionDevolucion);
            return View(inspeccionDevolucion);
        }

        // GET: InspeccionesDevolucion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var inspeccionDevolucion = await _context.InspeccionDevolucion.AsNoTracking()
                .Include(x => x.Devolucion)
                .Include(x => x.Empleado)
                .FirstOrDefaultAsync(m => m.InspeccionDevolucionId == id);
            if (inspeccionDevolucion == null)
            {
                return NotFound();
            }

            return View(inspeccionDevolucion);
        }

        // POST: InspeccionesDevolucion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var inspeccionDevolucion = await _context.InspeccionDevolucion.FindAsync(id);
            if (inspeccionDevolucion != null)
            {
                try
                {
                    _context.InspeccionDevolucion.Remove(inspeccionDevolucion);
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

        private bool InspeccionDevolucionExists(int id)
        {
            return _context.InspeccionDevolucion.Any(e => e.InspeccionDevolucionId == id);
        }

        private async Task CargarListasDesplegablesAsync(InspeccionDevolucion? modelo = null)
        {
            ViewData["DevolucionId"] = await _lookup.CrearSelectListAsync("Devolucion", modelo?.DevolucionId);
            ViewData["EmpleadoId"] = await _lookup.CrearSelectListAsync("Empleado", modelo?.EmpleadoId);
        }
    }
}
