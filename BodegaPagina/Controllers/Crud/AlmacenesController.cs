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
    public class AlmacenesController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public AlmacenesController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: Almacenes
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.Almacen.AsNoTracking().Include(x => x.Sucursal).Include(x => x.TipoAlmacen);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "AlmacenId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: Almacenes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var almacen = await _context.Almacen.AsNoTracking()
                .Include(x => x.Sucursal)
                .Include(x => x.TipoAlmacen)
                .FirstOrDefaultAsync(m => m.AlmacenId == id);
            if (almacen == null)
            {
                return NotFound();
            }

            return View(almacen);
        }

        // GET: Almacenes/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: Almacenes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AlmacenId,SucursalId,TipoAlmacenId,CodigoAlmacen,Nombre,Ubicacion,Activo,FechaAlta")] Almacen almacen)
        {
            ModelState.Remove("Sucursal");
            ModelState.Remove("TipoAlmacen");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(almacen);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(almacen);
            return View(almacen);
        }

        // GET: Almacenes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var almacen = await _context.Almacen.FindAsync(id);
            if (almacen == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(almacen);
            return View(almacen);
        }

        // POST: Almacenes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AlmacenId,SucursalId,TipoAlmacenId,CodigoAlmacen,Nombre,Ubicacion,Activo,FechaAlta")] Almacen almacen)
        {
            if (id != almacen.AlmacenId)
            {
                return NotFound();
            }

            ModelState.Remove("Sucursal");
            ModelState.Remove("TipoAlmacen");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(almacen);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AlmacenExists(almacen.AlmacenId))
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

            await CargarListasDesplegablesAsync(almacen);
            return View(almacen);
        }

        // GET: Almacenes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var almacen = await _context.Almacen.AsNoTracking()
                .Include(x => x.Sucursal)
                .Include(x => x.TipoAlmacen)
                .FirstOrDefaultAsync(m => m.AlmacenId == id);
            if (almacen == null)
            {
                return NotFound();
            }

            return View(almacen);
        }

        // POST: Almacenes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var almacen = await _context.Almacen.FindAsync(id);
            if (almacen != null)
            {
                try
                {
                    _context.Almacen.Remove(almacen);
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

        private bool AlmacenExists(int id)
        {
            return _context.Almacen.Any(e => e.AlmacenId == id);
        }

        private async Task CargarListasDesplegablesAsync(Almacen? modelo = null)
        {
            ViewData["SucursalId"] = await _lookup.CrearSelectListAsync("Sucursal", modelo?.SucursalId);
            ViewData["TipoAlmacenId"] = await _lookup.CrearSelectListAsync("TipoAlmacen", modelo?.TipoAlmacenId);
        }
    }
}
