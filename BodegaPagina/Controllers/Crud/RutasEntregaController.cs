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
    public class RutasEntregaController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public RutasEntregaController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: RutasEntrega
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.RutaEntrega.AsNoTracking().Include(x => x.Repartidor).Include(x => x.Sucursal).Include(x => x.Vehiculo);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "RutaEntregaId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: RutasEntrega/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaEntrega = await _context.RutaEntrega.AsNoTracking()
                .Include(x => x.Repartidor)
                .Include(x => x.Sucursal)
                .Include(x => x.Vehiculo)
                .FirstOrDefaultAsync(m => m.RutaEntregaId == id);
            if (rutaEntrega == null)
            {
                return NotFound();
            }

            return View(rutaEntrega);
        }

        // GET: RutasEntrega/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: RutasEntrega/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RutaEntregaId,NumeroRuta,SucursalId,RepartidorId,VehiculoId,FechaRuta,HoraInicioProgramada,HoraFinProgramada,EstadoRuta,KilometrosEstimados,Observaciones")] RutaEntrega rutaEntrega)
        {
            ModelState.Remove("Repartidor");
            ModelState.Remove("Sucursal");
            ModelState.Remove("Vehiculo");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(rutaEntrega);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(rutaEntrega);
            return View(rutaEntrega);
        }

        // GET: RutasEntrega/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaEntrega = await _context.RutaEntrega.FindAsync(id);
            if (rutaEntrega == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(rutaEntrega);
            return View(rutaEntrega);
        }

        // POST: RutasEntrega/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RutaEntregaId,NumeroRuta,SucursalId,RepartidorId,VehiculoId,FechaRuta,HoraInicioProgramada,HoraFinProgramada,EstadoRuta,KilometrosEstimados,Observaciones")] RutaEntrega rutaEntrega)
        {
            if (id != rutaEntrega.RutaEntregaId)
            {
                return NotFound();
            }

            ModelState.Remove("Repartidor");
            ModelState.Remove("Sucursal");
            ModelState.Remove("Vehiculo");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(rutaEntrega);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RutaEntregaExists(rutaEntrega.RutaEntregaId))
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

            await CargarListasDesplegablesAsync(rutaEntrega);
            return View(rutaEntrega);
        }

        // GET: RutasEntrega/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rutaEntrega = await _context.RutaEntrega.AsNoTracking()
                .Include(x => x.Repartidor)
                .Include(x => x.Sucursal)
                .Include(x => x.Vehiculo)
                .FirstOrDefaultAsync(m => m.RutaEntregaId == id);
            if (rutaEntrega == null)
            {
                return NotFound();
            }

            return View(rutaEntrega);
        }

        // POST: RutasEntrega/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rutaEntrega = await _context.RutaEntrega.FindAsync(id);
            if (rutaEntrega != null)
            {
                try
                {
                    _context.RutaEntrega.Remove(rutaEntrega);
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

        private bool RutaEntregaExists(int id)
        {
            return _context.RutaEntrega.Any(e => e.RutaEntregaId == id);
        }

        private async Task CargarListasDesplegablesAsync(RutaEntrega? modelo = null)
        {
            ViewData["RepartidorId"] = await _lookup.CrearSelectListAsync("Repartidor", modelo?.RepartidorId);
            ViewData["SucursalId"] = await _lookup.CrearSelectListAsync("Sucursal", modelo?.SucursalId);
            ViewData["VehiculoId"] = await _lookup.CrearSelectListAsync("Vehiculo", modelo?.VehiculoId);
        }
    }
}
