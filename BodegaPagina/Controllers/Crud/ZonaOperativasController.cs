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
    public class ZonaOperativasController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ZonaOperativasController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: ZonaOperativas
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.ZonaOperativa.AsNoTracking().Include(x => x.Region);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ZonaOperativaId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: ZonaOperativas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zonaOperativa = await _context.ZonaOperativa.AsNoTracking()
                .Include(x => x.Region)
                .FirstOrDefaultAsync(m => m.ZonaOperativaId == id);
            if (zonaOperativa == null)
            {
                return NotFound();
            }

            return View(zonaOperativa);
        }

        // GET: ZonaOperativas/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: ZonaOperativas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ZonaOperativaId,RegionId,CodigoZona,Nombre,Descripcion,Activa")] ZonaOperativa zonaOperativa)
        {
            ModelState.Remove("Region");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(zonaOperativa);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(zonaOperativa);
            return View(zonaOperativa);
        }

        // GET: ZonaOperativas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zonaOperativa = await _context.ZonaOperativa.FindAsync(id);
            if (zonaOperativa == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(zonaOperativa);
            return View(zonaOperativa);
        }

        // POST: ZonaOperativas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ZonaOperativaId,RegionId,CodigoZona,Nombre,Descripcion,Activa")] ZonaOperativa zonaOperativa)
        {
            if (id != zonaOperativa.ZonaOperativaId)
            {
                return NotFound();
            }

            ModelState.Remove("Region");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(zonaOperativa);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ZonaOperativaExists(zonaOperativa.ZonaOperativaId))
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

            await CargarListasDesplegablesAsync(zonaOperativa);
            return View(zonaOperativa);
        }

        // GET: ZonaOperativas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zonaOperativa = await _context.ZonaOperativa.AsNoTracking()
                .Include(x => x.Region)
                .FirstOrDefaultAsync(m => m.ZonaOperativaId == id);
            if (zonaOperativa == null)
            {
                return NotFound();
            }

            return View(zonaOperativa);
        }

        // POST: ZonaOperativas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var zonaOperativa = await _context.ZonaOperativa.FindAsync(id);
            if (zonaOperativa != null)
            {
                try
                {
                    _context.ZonaOperativa.Remove(zonaOperativa);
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

        private bool ZonaOperativaExists(int id)
        {
            return _context.ZonaOperativa.Any(e => e.ZonaOperativaId == id);
        }

        private async Task CargarListasDesplegablesAsync(ZonaOperativa? modelo = null)
        {
            ViewData["RegionId"] = await _lookup.CrearSelectListAsync("Region", modelo?.RegionId);
        }
    }
}
