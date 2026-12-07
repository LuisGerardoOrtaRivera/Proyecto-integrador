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
    public class ClienteTelefonosController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ClienteTelefonosController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: ClienteTelefonos
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.ClienteTelefono.AsNoTracking().Include(x => x.Cliente);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ClienteTelefonoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: ClienteTelefonos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteTelefono = await _context.ClienteTelefono.AsNoTracking()
                .Include(x => x.Cliente)
                .FirstOrDefaultAsync(m => m.ClienteTelefonoId == id);
            if (clienteTelefono == null)
            {
                return NotFound();
            }

            return View(clienteTelefono);
        }

        // GET: ClienteTelefonos/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: ClienteTelefonos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClienteTelefonoId,ClienteId,Telefono,TipoTelefono,EsPrincipal,EsVerificado,FechaVerificacion,FechaAlta")] ClienteTelefono clienteTelefono)
        {
            ModelState.Remove("Cliente");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(clienteTelefono);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(clienteTelefono);
            return View(clienteTelefono);
        }

        // GET: ClienteTelefonos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteTelefono = await _context.ClienteTelefono.FindAsync(id);
            if (clienteTelefono == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(clienteTelefono);
            return View(clienteTelefono);
        }

        // POST: ClienteTelefonos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClienteTelefonoId,ClienteId,Telefono,TipoTelefono,EsPrincipal,EsVerificado,FechaVerificacion,FechaAlta")] ClienteTelefono clienteTelefono)
        {
            if (id != clienteTelefono.ClienteTelefonoId)
            {
                return NotFound();
            }

            ModelState.Remove("Cliente");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(clienteTelefono);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteTelefonoExists(clienteTelefono.ClienteTelefonoId))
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

            await CargarListasDesplegablesAsync(clienteTelefono);
            return View(clienteTelefono);
        }

        // GET: ClienteTelefonos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteTelefono = await _context.ClienteTelefono.AsNoTracking()
                .Include(x => x.Cliente)
                .FirstOrDefaultAsync(m => m.ClienteTelefonoId == id);
            if (clienteTelefono == null)
            {
                return NotFound();
            }

            return View(clienteTelefono);
        }

        // POST: ClienteTelefonos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var clienteTelefono = await _context.ClienteTelefono.FindAsync(id);
            if (clienteTelefono != null)
            {
                try
                {
                    _context.ClienteTelefono.Remove(clienteTelefono);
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

        private bool ClienteTelefonoExists(int id)
        {
            return _context.ClienteTelefono.Any(e => e.ClienteTelefonoId == id);
        }

        private async Task CargarListasDesplegablesAsync(ClienteTelefono? modelo = null)
        {
            ViewData["ClienteId"] = await _lookup.CrearSelectListAsync("Cliente", modelo?.ClienteId);
        }
    }
}
