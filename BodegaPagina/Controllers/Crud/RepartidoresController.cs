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
    public class RepartidoresController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public RepartidoresController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: Repartidores
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.Repartidor.AsNoTracking().Include(x => x.Empleado);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "RepartidorId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: Repartidores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var repartidor = await _context.Repartidor.AsNoTracking()
                .Include(x => x.Empleado)
                .FirstOrDefaultAsync(m => m.RepartidorId == id);
            if (repartidor == null)
            {
                return NotFound();
            }

            return View(repartidor);
        }

        // GET: Repartidores/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: Repartidores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RepartidorId,EmpleadoId,CodigoRepartidor,NumeroLicencia,FechaVencimientoLicencia,TelefonoContacto,Activo")] Repartidor repartidor)
        {
            ModelState.Remove("Empleado");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(repartidor);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(repartidor);
            return View(repartidor);
        }

        // GET: Repartidores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var repartidor = await _context.Repartidor.FindAsync(id);
            if (repartidor == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(repartidor);
            return View(repartidor);
        }

        // POST: Repartidores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RepartidorId,EmpleadoId,CodigoRepartidor,NumeroLicencia,FechaVencimientoLicencia,TelefonoContacto,Activo")] Repartidor repartidor)
        {
            if (id != repartidor.RepartidorId)
            {
                return NotFound();
            }

            ModelState.Remove("Empleado");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(repartidor);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RepartidorExists(repartidor.RepartidorId))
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

            await CargarListasDesplegablesAsync(repartidor);
            return View(repartidor);
        }

        // GET: Repartidores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var repartidor = await _context.Repartidor.AsNoTracking()
                .Include(x => x.Empleado)
                .FirstOrDefaultAsync(m => m.RepartidorId == id);
            if (repartidor == null)
            {
                return NotFound();
            }

            return View(repartidor);
        }

        // POST: Repartidores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var repartidor = await _context.Repartidor.FindAsync(id);
            if (repartidor != null)
            {
                try
                {
                    _context.Repartidor.Remove(repartidor);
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

        private bool RepartidorExists(int id)
        {
            return _context.Repartidor.Any(e => e.RepartidorId == id);
        }

        private async Task CargarListasDesplegablesAsync(Repartidor? modelo = null)
        {
            ViewData["EmpleadoId"] = await _lookup.CrearSelectListAsync("Empleado", modelo?.EmpleadoId);
        }
    }
}
