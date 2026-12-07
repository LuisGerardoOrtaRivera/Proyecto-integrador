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
    public class PromocionesReglaDescuentoController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public PromocionesReglaDescuentoController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: PromocionesReglaDescuento
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.PromocionReglaDescuento.AsNoTracking().Include(x => x.Promocion).Include(x => x.ReglaDescuento);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "PromocionReglaDescuentoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: PromocionesReglaDescuento/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var promocionReglaDescuento = await _context.PromocionReglaDescuento.AsNoTracking()
                .Include(x => x.Promocion)
                .Include(x => x.ReglaDescuento)
                .FirstOrDefaultAsync(m => m.PromocionReglaDescuentoId == id);
            if (promocionReglaDescuento == null)
            {
                return NotFound();
            }

            return View(promocionReglaDescuento);
        }

        // GET: PromocionesReglaDescuento/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: PromocionesReglaDescuento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PromocionReglaDescuentoId,PromocionId,ReglaDescuentoId,Prioridad,Combinable")] PromocionReglaDescuento promocionReglaDescuento)
        {
            ModelState.Remove("Promocion");
            ModelState.Remove("ReglaDescuento");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(promocionReglaDescuento);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(promocionReglaDescuento);
            return View(promocionReglaDescuento);
        }

        // GET: PromocionesReglaDescuento/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var promocionReglaDescuento = await _context.PromocionReglaDescuento.FindAsync(id);
            if (promocionReglaDescuento == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(promocionReglaDescuento);
            return View(promocionReglaDescuento);
        }

        // POST: PromocionesReglaDescuento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PromocionReglaDescuentoId,PromocionId,ReglaDescuentoId,Prioridad,Combinable")] PromocionReglaDescuento promocionReglaDescuento)
        {
            if (id != promocionReglaDescuento.PromocionReglaDescuentoId)
            {
                return NotFound();
            }

            ModelState.Remove("Promocion");
            ModelState.Remove("ReglaDescuento");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(promocionReglaDescuento);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PromocionReglaDescuentoExists(promocionReglaDescuento.PromocionReglaDescuentoId))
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

            await CargarListasDesplegablesAsync(promocionReglaDescuento);
            return View(promocionReglaDescuento);
        }

        // GET: PromocionesReglaDescuento/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var promocionReglaDescuento = await _context.PromocionReglaDescuento.AsNoTracking()
                .Include(x => x.Promocion)
                .Include(x => x.ReglaDescuento)
                .FirstOrDefaultAsync(m => m.PromocionReglaDescuentoId == id);
            if (promocionReglaDescuento == null)
            {
                return NotFound();
            }

            return View(promocionReglaDescuento);
        }

        // POST: PromocionesReglaDescuento/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var promocionReglaDescuento = await _context.PromocionReglaDescuento.FindAsync(id);
            if (promocionReglaDescuento != null)
            {
                try
                {
                    _context.PromocionReglaDescuento.Remove(promocionReglaDescuento);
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

        private bool PromocionReglaDescuentoExists(int id)
        {
            return _context.PromocionReglaDescuento.Any(e => e.PromocionReglaDescuentoId == id);
        }

        private async Task CargarListasDesplegablesAsync(PromocionReglaDescuento? modelo = null)
        {
            ViewData["PromocionId"] = await _lookup.CrearSelectListAsync("Promocion", modelo?.PromocionId);
            ViewData["ReglaDescuentoId"] = await _lookup.CrearSelectListAsync("ReglaDescuento", modelo?.ReglaDescuentoId);
        }
    }
}
