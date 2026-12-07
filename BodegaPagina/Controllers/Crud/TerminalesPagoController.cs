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
    public class TerminalesPagoController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public TerminalesPagoController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: TerminalesPago
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.TerminalPago.AsNoTracking().Include(x => x.Caja);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "TerminalPagoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: TerminalesPago/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terminalPago = await _context.TerminalPago.AsNoTracking()
                .Include(x => x.Caja)
                .FirstOrDefaultAsync(m => m.TerminalPagoId == id);
            if (terminalPago == null)
            {
                return NotFound();
            }

            return View(terminalPago);
        }

        // GET: TerminalesPago/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: TerminalesPago/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TerminalPagoId,CajaId,NumeroTerminal,ProveedorTerminal,NumeroSerie,EstadoTerminal,FechaAlta,FechaBaja")] TerminalPago terminalPago)
        {
            ModelState.Remove("Caja");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(terminalPago);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(terminalPago);
            return View(terminalPago);
        }

        // GET: TerminalesPago/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terminalPago = await _context.TerminalPago.FindAsync(id);
            if (terminalPago == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(terminalPago);
            return View(terminalPago);
        }

        // POST: TerminalesPago/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TerminalPagoId,CajaId,NumeroTerminal,ProveedorTerminal,NumeroSerie,EstadoTerminal,FechaAlta,FechaBaja")] TerminalPago terminalPago)
        {
            if (id != terminalPago.TerminalPagoId)
            {
                return NotFound();
            }

            ModelState.Remove("Caja");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(terminalPago);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TerminalPagoExists(terminalPago.TerminalPagoId))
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

            await CargarListasDesplegablesAsync(terminalPago);
            return View(terminalPago);
        }

        // GET: TerminalesPago/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var terminalPago = await _context.TerminalPago.AsNoTracking()
                .Include(x => x.Caja)
                .FirstOrDefaultAsync(m => m.TerminalPagoId == id);
            if (terminalPago == null)
            {
                return NotFound();
            }

            return View(terminalPago);
        }

        // POST: TerminalesPago/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var terminalPago = await _context.TerminalPago.FindAsync(id);
            if (terminalPago != null)
            {
                try
                {
                    _context.TerminalPago.Remove(terminalPago);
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

        private bool TerminalPagoExists(int id)
        {
            return _context.TerminalPago.Any(e => e.TerminalPagoId == id);
        }

        private async Task CargarListasDesplegablesAsync(TerminalPago? modelo = null)
        {
            ViewData["CajaId"] = await _lookup.CrearSelectListAsync("Caja", modelo?.CajaId);
        }
    }
}
