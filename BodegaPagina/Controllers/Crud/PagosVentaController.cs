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
    public class PagosVentaController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public PagosVentaController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: PagosVenta
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.PagoVenta.AsNoTracking().Include(x => x.MetodoPago).Include(x => x.TerminalPago).Include(x => x.Venta);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "PagoVentaId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: PagosVenta/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pagoVenta = await _context.PagoVenta.AsNoTracking()
                .Include(x => x.MetodoPago)
                .Include(x => x.TerminalPago)
                .Include(x => x.Venta)
                .FirstOrDefaultAsync(m => m.PagoVentaId == id);
            if (pagoVenta == null)
            {
                return NotFound();
            }

            return View(pagoVenta);
        }

        // GET: PagosVenta/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: PagosVenta/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PagoVentaId,VentaId,MetodoPagoId,TerminalPagoId,FechaHoraPago,Importe,ReferenciaTransaccion,EstadoPago")] PagoVenta pagoVenta)
        {
            ModelState.Remove("MetodoPago");
            ModelState.Remove("TerminalPago");
            ModelState.Remove("Venta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(pagoVenta);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(pagoVenta);
            return View(pagoVenta);
        }

        // GET: PagosVenta/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pagoVenta = await _context.PagoVenta.FindAsync(id);
            if (pagoVenta == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(pagoVenta);
            return View(pagoVenta);
        }

        // POST: PagosVenta/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PagoVentaId,VentaId,MetodoPagoId,TerminalPagoId,FechaHoraPago,Importe,ReferenciaTransaccion,EstadoPago")] PagoVenta pagoVenta)
        {
            if (id != pagoVenta.PagoVentaId)
            {
                return NotFound();
            }

            ModelState.Remove("MetodoPago");
            ModelState.Remove("TerminalPago");
            ModelState.Remove("Venta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pagoVenta);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PagoVentaExists(pagoVenta.PagoVentaId))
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

            await CargarListasDesplegablesAsync(pagoVenta);
            return View(pagoVenta);
        }

        // GET: PagosVenta/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pagoVenta = await _context.PagoVenta.AsNoTracking()
                .Include(x => x.MetodoPago)
                .Include(x => x.TerminalPago)
                .Include(x => x.Venta)
                .FirstOrDefaultAsync(m => m.PagoVentaId == id);
            if (pagoVenta == null)
            {
                return NotFound();
            }

            return View(pagoVenta);
        }

        // POST: PagosVenta/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pagoVenta = await _context.PagoVenta.FindAsync(id);
            if (pagoVenta != null)
            {
                try
                {
                    _context.PagoVenta.Remove(pagoVenta);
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

        private bool PagoVentaExists(int id)
        {
            return _context.PagoVenta.Any(e => e.PagoVentaId == id);
        }

        private async Task CargarListasDesplegablesAsync(PagoVenta? modelo = null)
        {
            ViewData["MetodoPagoId"] = await _lookup.CrearSelectListAsync("MetodoPago", modelo?.MetodoPagoId);
            ViewData["TerminalPagoId"] = await _lookup.CrearSelectListAsync("TerminalPago", modelo?.TerminalPagoId);
            ViewData["VentaId"] = await _lookup.CrearSelectListAsync("Venta", modelo?.VentaId);
        }
    }
}
