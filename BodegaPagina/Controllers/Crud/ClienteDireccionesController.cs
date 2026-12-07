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
    public class ClienteDireccionesController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ClienteDireccionesController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: ClienteDirecciones
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.ClienteDireccion.AsNoTracking().Include(x => x.Cliente).Include(x => x.Direccion).Include(x => x.TipoDireccion);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ClienteDireccionId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: ClienteDirecciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteDireccion = await _context.ClienteDireccion.AsNoTracking()
                .Include(x => x.Cliente)
                .Include(x => x.Direccion)
                .Include(x => x.TipoDireccion)
                .FirstOrDefaultAsync(m => m.ClienteDireccionId == id);
            if (clienteDireccion == null)
            {
                return NotFound();
            }

            return View(clienteDireccion);
        }

        // GET: ClienteDirecciones/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: ClienteDirecciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClienteDireccionId,ClienteId,DireccionId,TipoDireccionId,FechaInicio,FechaFin,EsPrincipal,InstruccionesEntrega")] ClienteDireccion clienteDireccion)
        {
            ModelState.Remove("Cliente");
            ModelState.Remove("Direccion");
            ModelState.Remove("TipoDireccion");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(clienteDireccion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(clienteDireccion);
            return View(clienteDireccion);
        }

        // GET: ClienteDirecciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteDireccion = await _context.ClienteDireccion.FindAsync(id);
            if (clienteDireccion == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(clienteDireccion);
            return View(clienteDireccion);
        }

        // POST: ClienteDirecciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClienteDireccionId,ClienteId,DireccionId,TipoDireccionId,FechaInicio,FechaFin,EsPrincipal,InstruccionesEntrega")] ClienteDireccion clienteDireccion)
        {
            if (id != clienteDireccion.ClienteDireccionId)
            {
                return NotFound();
            }

            ModelState.Remove("Cliente");
            ModelState.Remove("Direccion");
            ModelState.Remove("TipoDireccion");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(clienteDireccion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteDireccionExists(clienteDireccion.ClienteDireccionId))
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

            await CargarListasDesplegablesAsync(clienteDireccion);
            return View(clienteDireccion);
        }

        // GET: ClienteDirecciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteDireccion = await _context.ClienteDireccion.AsNoTracking()
                .Include(x => x.Cliente)
                .Include(x => x.Direccion)
                .Include(x => x.TipoDireccion)
                .FirstOrDefaultAsync(m => m.ClienteDireccionId == id);
            if (clienteDireccion == null)
            {
                return NotFound();
            }

            return View(clienteDireccion);
        }

        // POST: ClienteDirecciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var clienteDireccion = await _context.ClienteDireccion.FindAsync(id);
            if (clienteDireccion != null)
            {
                try
                {
                    _context.ClienteDireccion.Remove(clienteDireccion);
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

        private bool ClienteDireccionExists(int id)
        {
            return _context.ClienteDireccion.Any(e => e.ClienteDireccionId == id);
        }

        private async Task CargarListasDesplegablesAsync(ClienteDireccion? modelo = null)
        {
            ViewData["ClienteId"] = await _lookup.CrearSelectListAsync("Cliente", modelo?.ClienteId);
            ViewData["DireccionId"] = await _lookup.CrearSelectListAsync("Direccion", modelo?.DireccionId);
            ViewData["TipoDireccionId"] = await _lookup.CrearSelectListAsync("TipoDireccion", modelo?.TipoDireccionId);
        }
    }
}
