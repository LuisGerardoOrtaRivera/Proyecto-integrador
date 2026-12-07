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
    public class ReembolsosController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ReembolsosController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: Reembolsos
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.Reembolso.AsNoTracking().Include(x => x.Devolucion).Include(x => x.MetodoReembolso).Include(x => x.PagoVenta);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ReembolsoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: Reembolsos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reembolso = await _context.Reembolso.AsNoTracking()
                .Include(x => x.Devolucion)
                .Include(x => x.MetodoReembolso)
                .Include(x => x.PagoVenta)
                .FirstOrDefaultAsync(m => m.ReembolsoId == id);
            if (reembolso == null)
            {
                return NotFound();
            }

            return View(reembolso);
        }

        // GET: Reembolsos/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: Reembolsos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReembolsoId,NumeroReembolso,DevolucionId,MetodoReembolsoId,PagoVentaId,Importe,EstadoReembolso,FechaSolicitud,FechaProcesamiento,ReferenciaTransaccion")] Reembolso reembolso)
        {
            ModelState.Remove("Devolucion");
            ModelState.Remove("MetodoReembolso");
            ModelState.Remove("PagoVenta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(reembolso);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(reembolso);
            return View(reembolso);
        }

        // GET: Reembolsos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reembolso = await _context.Reembolso.FindAsync(id);
            if (reembolso == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(reembolso);
            return View(reembolso);
        }

        // POST: Reembolsos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReembolsoId,NumeroReembolso,DevolucionId,MetodoReembolsoId,PagoVentaId,Importe,EstadoReembolso,FechaSolicitud,FechaProcesamiento,ReferenciaTransaccion")] Reembolso reembolso)
        {
            if (id != reembolso.ReembolsoId)
            {
                return NotFound();
            }

            ModelState.Remove("Devolucion");
            ModelState.Remove("MetodoReembolso");
            ModelState.Remove("PagoVenta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reembolso);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReembolsoExists(reembolso.ReembolsoId))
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

            await CargarListasDesplegablesAsync(reembolso);
            return View(reembolso);
        }

        // GET: Reembolsos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reembolso = await _context.Reembolso.AsNoTracking()
                .Include(x => x.Devolucion)
                .Include(x => x.MetodoReembolso)
                .Include(x => x.PagoVenta)
                .FirstOrDefaultAsync(m => m.ReembolsoId == id);
            if (reembolso == null)
            {
                return NotFound();
            }

            return View(reembolso);
        }

        // POST: Reembolsos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reembolso = await _context.Reembolso.FindAsync(id);
            if (reembolso != null)
            {
                try
                {
                    _context.Reembolso.Remove(reembolso);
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

        private bool ReembolsoExists(int id)
        {
            return _context.Reembolso.Any(e => e.ReembolsoId == id);
        }

        private async Task CargarListasDesplegablesAsync(Reembolso? modelo = null)
        {
            ViewData["DevolucionId"] = await _lookup.CrearSelectListAsync("Devolucion", modelo?.DevolucionId);
            ViewData["MetodoReembolsoId"] = await _lookup.CrearSelectListAsync("MetodoReembolso", modelo?.MetodoReembolsoId);
            ViewData["PagoVentaId"] = await _lookup.CrearSelectListAsync("PagoVenta", modelo?.PagoVentaId);
        }
    }
}
