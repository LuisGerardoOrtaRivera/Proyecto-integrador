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
    public class ClienteCuponesController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ClienteCuponesController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: ClienteCupones
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.ClienteCupon.AsNoTracking().Include(x => x.Cliente).Include(x => x.Cupon).Include(x => x.Venta);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ClienteCuponId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: ClienteCupones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteCupon = await _context.ClienteCupon.AsNoTracking()
                .Include(x => x.Cliente)
                .Include(x => x.Cupon)
                .Include(x => x.Venta)
                .FirstOrDefaultAsync(m => m.ClienteCuponId == id);
            if (clienteCupon == null)
            {
                return NotFound();
            }

            return View(clienteCupon);
        }

        // GET: ClienteCupones/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: ClienteCupones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClienteCuponId,ClienteId,CuponId,VentaId,FechaAsignacion,FechaCanje,Estado")] ClienteCupon clienteCupon)
        {
            ModelState.Remove("Cliente");
            ModelState.Remove("Cupon");
            ModelState.Remove("Venta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(clienteCupon);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(clienteCupon);
            return View(clienteCupon);
        }

        // GET: ClienteCupones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteCupon = await _context.ClienteCupon.FindAsync(id);
            if (clienteCupon == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(clienteCupon);
            return View(clienteCupon);
        }

        // POST: ClienteCupones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClienteCuponId,ClienteId,CuponId,VentaId,FechaAsignacion,FechaCanje,Estado")] ClienteCupon clienteCupon)
        {
            if (id != clienteCupon.ClienteCuponId)
            {
                return NotFound();
            }

            ModelState.Remove("Cliente");
            ModelState.Remove("Cupon");
            ModelState.Remove("Venta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(clienteCupon);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteCuponExists(clienteCupon.ClienteCuponId))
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

            await CargarListasDesplegablesAsync(clienteCupon);
            return View(clienteCupon);
        }

        // GET: ClienteCupones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteCupon = await _context.ClienteCupon.AsNoTracking()
                .Include(x => x.Cliente)
                .Include(x => x.Cupon)
                .Include(x => x.Venta)
                .FirstOrDefaultAsync(m => m.ClienteCuponId == id);
            if (clienteCupon == null)
            {
                return NotFound();
            }

            return View(clienteCupon);
        }

        // POST: ClienteCupones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var clienteCupon = await _context.ClienteCupon.FindAsync(id);
            if (clienteCupon != null)
            {
                try
                {
                    _context.ClienteCupon.Remove(clienteCupon);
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

        private bool ClienteCuponExists(int id)
        {
            return _context.ClienteCupon.Any(e => e.ClienteCuponId == id);
        }

        private async Task CargarListasDesplegablesAsync(ClienteCupon? modelo = null)
        {
            ViewData["ClienteId"] = await _lookup.CrearSelectListAsync("Cliente", modelo?.ClienteId);
            ViewData["CuponId"] = await _lookup.CrearSelectListAsync("Cupon", modelo?.CuponId);
            ViewData["VentaId"] = await _lookup.CrearSelectListAsync("Venta", modelo?.VentaId);
        }
    }
}
