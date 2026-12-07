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
    public class AutorizacionesDevolucionController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public AutorizacionesDevolucionController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: AutorizacionesDevolucion
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.AutorizacionDevolucion.AsNoTracking().Include(x => x.Devolucion).Include(x => x.Empleado);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "AutorizacionDevolucionId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: AutorizacionesDevolucion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var autorizacionDevolucion = await _context.AutorizacionDevolucion.AsNoTracking()
                .Include(x => x.Devolucion)
                .Include(x => x.Empleado)
                .FirstOrDefaultAsync(m => m.AutorizacionDevolucionId == id);
            if (autorizacionDevolucion == null)
            {
                return NotFound();
            }

            return View(autorizacionDevolucion);
        }

        // GET: AutorizacionesDevolucion/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: AutorizacionesDevolucion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AutorizacionDevolucionId,DevolucionId,EmpleadoId,FechaDecision,Decision,ImporteMaximoAutorizado,Comentario")] AutorizacionDevolucion autorizacionDevolucion)
        {
            ModelState.Remove("Devolucion");
            ModelState.Remove("Empleado");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(autorizacionDevolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(autorizacionDevolucion);
            return View(autorizacionDevolucion);
        }

        // GET: AutorizacionesDevolucion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var autorizacionDevolucion = await _context.AutorizacionDevolucion.FindAsync(id);
            if (autorizacionDevolucion == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(autorizacionDevolucion);
            return View(autorizacionDevolucion);
        }

        // POST: AutorizacionesDevolucion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AutorizacionDevolucionId,DevolucionId,EmpleadoId,FechaDecision,Decision,ImporteMaximoAutorizado,Comentario")] AutorizacionDevolucion autorizacionDevolucion)
        {
            if (id != autorizacionDevolucion.AutorizacionDevolucionId)
            {
                return NotFound();
            }

            ModelState.Remove("Devolucion");
            ModelState.Remove("Empleado");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(autorizacionDevolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AutorizacionDevolucionExists(autorizacionDevolucion.AutorizacionDevolucionId))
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

            await CargarListasDesplegablesAsync(autorizacionDevolucion);
            return View(autorizacionDevolucion);
        }

        // GET: AutorizacionesDevolucion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var autorizacionDevolucion = await _context.AutorizacionDevolucion.AsNoTracking()
                .Include(x => x.Devolucion)
                .Include(x => x.Empleado)
                .FirstOrDefaultAsync(m => m.AutorizacionDevolucionId == id);
            if (autorizacionDevolucion == null)
            {
                return NotFound();
            }

            return View(autorizacionDevolucion);
        }

        // POST: AutorizacionesDevolucion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var autorizacionDevolucion = await _context.AutorizacionDevolucion.FindAsync(id);
            if (autorizacionDevolucion != null)
            {
                try
                {
                    _context.AutorizacionDevolucion.Remove(autorizacionDevolucion);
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

        private bool AutorizacionDevolucionExists(int id)
        {
            return _context.AutorizacionDevolucion.Any(e => e.AutorizacionDevolucionId == id);
        }

        private async Task CargarListasDesplegablesAsync(AutorizacionDevolucion? modelo = null)
        {
            ViewData["DevolucionId"] = await _lookup.CrearSelectListAsync("Devolucion", modelo?.DevolucionId);
            ViewData["EmpleadoId"] = await _lookup.CrearSelectListAsync("Empleado", modelo?.EmpleadoId);
        }
    }
}
