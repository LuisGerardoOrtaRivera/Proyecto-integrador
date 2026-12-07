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
    public class MovimientosPuntosController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public MovimientosPuntosController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: MovimientosPuntos
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.MovimientoPuntos.AsNoTracking().Include(x => x.ClienteProgramaLealtad).Include(x => x.Venta);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "MovimientoPuntosId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: MovimientosPuntos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoPuntos = await _context.MovimientoPuntos.AsNoTracking()
                .Include(x => x.ClienteProgramaLealtad)
                .Include(x => x.Venta)
                .FirstOrDefaultAsync(m => m.MovimientoPuntosId == id);
            if (movimientoPuntos == null)
            {
                return NotFound();
            }

            return View(movimientoPuntos);
        }

        // GET: MovimientosPuntos/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: MovimientosPuntos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MovimientoPuntosId,ClienteProgramaLealtadId,VentaId,TipoMovimiento,Puntos,FechaMovimiento,FechaVencimiento,Referencia,Descripcion")] MovimientoPuntos movimientoPuntos)
        {
            ModelState.Remove("ClienteProgramaLealtad");
            ModelState.Remove("Venta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(movimientoPuntos);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(movimientoPuntos);
            return View(movimientoPuntos);
        }

        // GET: MovimientosPuntos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoPuntos = await _context.MovimientoPuntos.FindAsync(id);
            if (movimientoPuntos == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(movimientoPuntos);
            return View(movimientoPuntos);
        }

        // POST: MovimientosPuntos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MovimientoPuntosId,ClienteProgramaLealtadId,VentaId,TipoMovimiento,Puntos,FechaMovimiento,FechaVencimiento,Referencia,Descripcion")] MovimientoPuntos movimientoPuntos)
        {
            if (id != movimientoPuntos.MovimientoPuntosId)
            {
                return NotFound();
            }

            ModelState.Remove("ClienteProgramaLealtad");
            ModelState.Remove("Venta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(movimientoPuntos);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovimientoPuntosExists(movimientoPuntos.MovimientoPuntosId))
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

            await CargarListasDesplegablesAsync(movimientoPuntos);
            return View(movimientoPuntos);
        }

        // GET: MovimientosPuntos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movimientoPuntos = await _context.MovimientoPuntos.AsNoTracking()
                .Include(x => x.ClienteProgramaLealtad)
                .Include(x => x.Venta)
                .FirstOrDefaultAsync(m => m.MovimientoPuntosId == id);
            if (movimientoPuntos == null)
            {
                return NotFound();
            }

            return View(movimientoPuntos);
        }

        // POST: MovimientosPuntos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movimientoPuntos = await _context.MovimientoPuntos.FindAsync(id);
            if (movimientoPuntos != null)
            {
                try
                {
                    _context.MovimientoPuntos.Remove(movimientoPuntos);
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

        private bool MovimientoPuntosExists(int id)
        {
            return _context.MovimientoPuntos.Any(e => e.MovimientoPuntosId == id);
        }

        private async Task CargarListasDesplegablesAsync(MovimientoPuntos? modelo = null)
        {
            ViewData["ClienteProgramaLealtadId"] = await _lookup.CrearSelectListAsync("ClienteProgramaLealtad", modelo?.ClienteProgramaLealtadId);
            ViewData["VentaId"] = await _lookup.CrearSelectListAsync("Venta", modelo?.VentaId);
        }
    }
}
