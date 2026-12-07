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
    public class EmpleadoDireccionesController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public EmpleadoDireccionesController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: EmpleadoDirecciones
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.EmpleadoDireccion.AsNoTracking().Include(x => x.Direccion).Include(x => x.Empleado).Include(x => x.TipoDireccion);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "EmpleadoDireccionId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: EmpleadoDirecciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var empleadoDireccion = await _context.EmpleadoDireccion.AsNoTracking()
                .Include(x => x.Direccion)
                .Include(x => x.Empleado)
                .Include(x => x.TipoDireccion)
                .FirstOrDefaultAsync(m => m.EmpleadoDireccionId == id);
            if (empleadoDireccion == null)
            {
                return NotFound();
            }

            return View(empleadoDireccion);
        }

        // GET: EmpleadoDirecciones/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: EmpleadoDirecciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmpleadoDireccionId,EmpleadoId,DireccionId,TipoDireccionId,FechaInicio,FechaFin,EsPrincipal")] EmpleadoDireccion empleadoDireccion)
        {
            ModelState.Remove("Direccion");
            ModelState.Remove("Empleado");
            ModelState.Remove("TipoDireccion");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(empleadoDireccion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(empleadoDireccion);
            return View(empleadoDireccion);
        }

        // GET: EmpleadoDirecciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var empleadoDireccion = await _context.EmpleadoDireccion.FindAsync(id);
            if (empleadoDireccion == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(empleadoDireccion);
            return View(empleadoDireccion);
        }

        // POST: EmpleadoDirecciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EmpleadoDireccionId,EmpleadoId,DireccionId,TipoDireccionId,FechaInicio,FechaFin,EsPrincipal")] EmpleadoDireccion empleadoDireccion)
        {
            if (id != empleadoDireccion.EmpleadoDireccionId)
            {
                return NotFound();
            }

            ModelState.Remove("Direccion");
            ModelState.Remove("Empleado");
            ModelState.Remove("TipoDireccion");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(empleadoDireccion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmpleadoDireccionExists(empleadoDireccion.EmpleadoDireccionId))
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

            await CargarListasDesplegablesAsync(empleadoDireccion);
            return View(empleadoDireccion);
        }

        // GET: EmpleadoDirecciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var empleadoDireccion = await _context.EmpleadoDireccion.AsNoTracking()
                .Include(x => x.Direccion)
                .Include(x => x.Empleado)
                .Include(x => x.TipoDireccion)
                .FirstOrDefaultAsync(m => m.EmpleadoDireccionId == id);
            if (empleadoDireccion == null)
            {
                return NotFound();
            }

            return View(empleadoDireccion);
        }

        // POST: EmpleadoDirecciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var empleadoDireccion = await _context.EmpleadoDireccion.FindAsync(id);
            if (empleadoDireccion != null)
            {
                try
                {
                    _context.EmpleadoDireccion.Remove(empleadoDireccion);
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

        private bool EmpleadoDireccionExists(int id)
        {
            return _context.EmpleadoDireccion.Any(e => e.EmpleadoDireccionId == id);
        }

        private async Task CargarListasDesplegablesAsync(EmpleadoDireccion? modelo = null)
        {
            ViewData["DireccionId"] = await _lookup.CrearSelectListAsync("Direccion", modelo?.DireccionId);
            ViewData["EmpleadoId"] = await _lookup.CrearSelectListAsync("Empleado", modelo?.EmpleadoId);
            ViewData["TipoDireccionId"] = await _lookup.CrearSelectListAsync("TipoDireccion", modelo?.TipoDireccionId);
        }
    }
}
