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
    public class TurnosCajaCrudController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public TurnosCajaCrudController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: TurnosCajaCrud
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.TurnoCaja.AsNoTracking().Include(x => x.Caja).Include(x => x.EmpleadoApertura).Include(x => x.EmpleadoCierre);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "TurnoCajaId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: TurnosCajaCrud/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turnoCaja = await _context.TurnoCaja.AsNoTracking()
                .Include(x => x.Caja)
                .Include(x => x.EmpleadoApertura)
                .Include(x => x.EmpleadoCierre)
                .FirstOrDefaultAsync(m => m.TurnoCajaId == id);
            if (turnoCaja == null)
            {
                return NotFound();
            }

            return View(turnoCaja);
        }

        // GET: TurnosCajaCrud/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: TurnosCajaCrud/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TurnoCajaId,CajaId,EmpleadoAperturaId,EmpleadoCierreId,FechaHoraApertura,FechaHoraCierre,FondoInicial,EfectivoContadoCierre,EstadoTurno,Observaciones")] TurnoCaja turnoCaja)
        {
            ModelState.Remove("Caja");
            ModelState.Remove("EmpleadoApertura");
            ModelState.Remove("EmpleadoCierre");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(turnoCaja);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(turnoCaja);
            return View(turnoCaja);
        }

        // GET: TurnosCajaCrud/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turnoCaja = await _context.TurnoCaja.FindAsync(id);
            if (turnoCaja == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(turnoCaja);
            return View(turnoCaja);
        }

        // POST: TurnosCajaCrud/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TurnoCajaId,CajaId,EmpleadoAperturaId,EmpleadoCierreId,FechaHoraApertura,FechaHoraCierre,FondoInicial,EfectivoContadoCierre,EstadoTurno,Observaciones")] TurnoCaja turnoCaja)
        {
            if (id != turnoCaja.TurnoCajaId)
            {
                return NotFound();
            }

            ModelState.Remove("Caja");
            ModelState.Remove("EmpleadoApertura");
            ModelState.Remove("EmpleadoCierre");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(turnoCaja);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TurnoCajaExists(turnoCaja.TurnoCajaId))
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

            await CargarListasDesplegablesAsync(turnoCaja);
            return View(turnoCaja);
        }

        // GET: TurnosCajaCrud/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var turnoCaja = await _context.TurnoCaja.AsNoTracking()
                .Include(x => x.Caja)
                .Include(x => x.EmpleadoApertura)
                .Include(x => x.EmpleadoCierre)
                .FirstOrDefaultAsync(m => m.TurnoCajaId == id);
            if (turnoCaja == null)
            {
                return NotFound();
            }

            return View(turnoCaja);
        }

        // POST: TurnosCajaCrud/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var turnoCaja = await _context.TurnoCaja.FindAsync(id);
            if (turnoCaja != null)
            {
                try
                {
                    _context.TurnoCaja.Remove(turnoCaja);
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

        private bool TurnoCajaExists(int id)
        {
            return _context.TurnoCaja.Any(e => e.TurnoCajaId == id);
        }

        private async Task CargarListasDesplegablesAsync(TurnoCaja? modelo = null)
        {
            ViewData["CajaId"] = await _lookup.CrearSelectListAsync("Caja", modelo?.CajaId);
            ViewData["EmpleadoAperturaId"] = await _lookup.CrearSelectListAsync("Empleado", modelo?.EmpleadoAperturaId);
            ViewData["EmpleadoCierreId"] = await _lookup.CrearSelectListAsync("Empleado", modelo?.EmpleadoCierreId);
        }
    }
}
