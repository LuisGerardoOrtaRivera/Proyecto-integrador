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
    public class PermisosSistemaController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public PermisosSistemaController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: PermisosSistema
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.PermisoSistema.AsNoTracking();
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "PermisoSistemaId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: PermisosSistema/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var permisoSistema = await _context.PermisoSistema.AsNoTracking()
                .FirstOrDefaultAsync(m => m.PermisoSistemaId == id);
            if (permisoSistema == null)
            {
                return NotFound();
            }

            return View(permisoSistema);
        }

        // GET: PermisosSistema/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: PermisosSistema/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PermisoSistemaId,CodigoPermiso,NombrePermiso,Modulo,Recurso,Accion,Descripcion,Activo")] PermisoSistema permisoSistema)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(permisoSistema);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(permisoSistema);
            return View(permisoSistema);
        }

        // GET: PermisosSistema/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var permisoSistema = await _context.PermisoSistema.FindAsync(id);
            if (permisoSistema == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(permisoSistema);
            return View(permisoSistema);
        }

        // POST: PermisosSistema/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PermisoSistemaId,CodigoPermiso,NombrePermiso,Modulo,Recurso,Accion,Descripcion,Activo")] PermisoSistema permisoSistema)
        {
            if (id != permisoSistema.PermisoSistemaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(permisoSistema);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PermisoSistemaExists(permisoSistema.PermisoSistemaId))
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

            await CargarListasDesplegablesAsync(permisoSistema);
            return View(permisoSistema);
        }

        // GET: PermisosSistema/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var permisoSistema = await _context.PermisoSistema.AsNoTracking()
                .FirstOrDefaultAsync(m => m.PermisoSistemaId == id);
            if (permisoSistema == null)
            {
                return NotFound();
            }

            return View(permisoSistema);
        }

        // POST: PermisosSistema/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var permisoSistema = await _context.PermisoSistema.FindAsync(id);
            if (permisoSistema != null)
            {
                try
                {
                    _context.PermisoSistema.Remove(permisoSistema);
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

        private bool PermisoSistemaExists(int id)
        {
            return _context.PermisoSistema.Any(e => e.PermisoSistemaId == id);
        }

        private async Task CargarListasDesplegablesAsync(PermisoSistema? modelo = null)
        {
        }
    }
}
