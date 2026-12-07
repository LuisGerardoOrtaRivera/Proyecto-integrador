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
    public class TiposAlmacenController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public TiposAlmacenController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: TiposAlmacen
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.TipoAlmacen.AsNoTracking();
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "TipoAlmacenId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: TiposAlmacen/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoAlmacen = await _context.TipoAlmacen.AsNoTracking()
                .FirstOrDefaultAsync(m => m.TipoAlmacenId == id);
            if (tipoAlmacen == null)
            {
                return NotFound();
            }

            return View(tipoAlmacen);
        }

        // GET: TiposAlmacen/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: TiposAlmacen/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TipoAlmacenId,CodigoTipoAlmacen,NombreTipoAlmacen,Descripcion,EsRefrigerado,Activo")] TipoAlmacen tipoAlmacen)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(tipoAlmacen);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(tipoAlmacen);
            return View(tipoAlmacen);
        }

        // GET: TiposAlmacen/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoAlmacen = await _context.TipoAlmacen.FindAsync(id);
            if (tipoAlmacen == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(tipoAlmacen);
            return View(tipoAlmacen);
        }

        // POST: TiposAlmacen/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TipoAlmacenId,CodigoTipoAlmacen,NombreTipoAlmacen,Descripcion,EsRefrigerado,Activo")] TipoAlmacen tipoAlmacen)
        {
            if (id != tipoAlmacen.TipoAlmacenId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tipoAlmacen);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TipoAlmacenExists(tipoAlmacen.TipoAlmacenId))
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

            await CargarListasDesplegablesAsync(tipoAlmacen);
            return View(tipoAlmacen);
        }

        // GET: TiposAlmacen/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoAlmacen = await _context.TipoAlmacen.AsNoTracking()
                .FirstOrDefaultAsync(m => m.TipoAlmacenId == id);
            if (tipoAlmacen == null)
            {
                return NotFound();
            }

            return View(tipoAlmacen);
        }

        // POST: TiposAlmacen/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipoAlmacen = await _context.TipoAlmacen.FindAsync(id);
            if (tipoAlmacen != null)
            {
                try
                {
                    _context.TipoAlmacen.Remove(tipoAlmacen);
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

        private bool TipoAlmacenExists(int id)
        {
            return _context.TipoAlmacen.Any(e => e.TipoAlmacenId == id);
        }

        private async Task CargarListasDesplegablesAsync(TipoAlmacen? modelo = null)
        {
        }
    }
}
