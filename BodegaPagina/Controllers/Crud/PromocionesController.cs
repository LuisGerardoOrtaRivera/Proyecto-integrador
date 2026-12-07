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
    public class PromocionesController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public PromocionesController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: Promociones
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.Promocion.AsNoTracking().Include(x => x.CampanaPromocional).Include(x => x.ReglaDescuento);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "PromocionId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: Promociones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var promocion = await _context.Promocion.AsNoTracking()
                .Include(x => x.CampanaPromocional)
                .Include(x => x.ReglaDescuento)
                .FirstOrDefaultAsync(m => m.PromocionId == id);
            if (promocion == null)
            {
                return NotFound();
            }

            return View(promocion);
        }

        // GET: Promociones/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: Promociones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PromocionId,CampanaPromocionalId,ReglaDescuentoId,CodigoPromocion,Nombre,TipoDescuento,ValorDescuento,CompraMinima,DescuentoMaximo,FechaInicio,FechaFin,Activa")] Promocion promocion)
        {
            ModelState.Remove("CampanaPromocional");
            ModelState.Remove("ReglaDescuento");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(promocion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(promocion);
            return View(promocion);
        }

        // GET: Promociones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var promocion = await _context.Promocion.FindAsync(id);
            if (promocion == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(promocion);
            return View(promocion);
        }

        // POST: Promociones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PromocionId,CampanaPromocionalId,ReglaDescuentoId,CodigoPromocion,Nombre,TipoDescuento,ValorDescuento,CompraMinima,DescuentoMaximo,FechaInicio,FechaFin,Activa")] Promocion promocion)
        {
            if (id != promocion.PromocionId)
            {
                return NotFound();
            }

            ModelState.Remove("CampanaPromocional");
            ModelState.Remove("ReglaDescuento");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(promocion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PromocionExists(promocion.PromocionId))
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

            await CargarListasDesplegablesAsync(promocion);
            return View(promocion);
        }

        // GET: Promociones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var promocion = await _context.Promocion.AsNoTracking()
                .Include(x => x.CampanaPromocional)
                .Include(x => x.ReglaDescuento)
                .FirstOrDefaultAsync(m => m.PromocionId == id);
            if (promocion == null)
            {
                return NotFound();
            }

            return View(promocion);
        }

        // POST: Promociones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var promocion = await _context.Promocion.FindAsync(id);
            if (promocion != null)
            {
                try
                {
                    _context.Promocion.Remove(promocion);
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

        private bool PromocionExists(int id)
        {
            return _context.Promocion.Any(e => e.PromocionId == id);
        }

        private async Task CargarListasDesplegablesAsync(Promocion? modelo = null)
        {
            ViewData["CampanaPromocionalId"] = await _lookup.CrearSelectListAsync("CampanaPromocional", modelo?.CampanaPromocionalId);
            ViewData["ReglaDescuentoId"] = await _lookup.CrearSelectListAsync("ReglaDescuento", modelo?.ReglaDescuentoId);
        }
    }
}
