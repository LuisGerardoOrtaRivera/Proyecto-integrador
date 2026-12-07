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
    public class ClienteCorreosController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ClienteCorreosController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: ClienteCorreos
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.ClienteCorreo.AsNoTracking().Include(x => x.Cliente);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ClienteCorreoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: ClienteCorreos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteCorreo = await _context.ClienteCorreo.AsNoTracking()
                .Include(x => x.Cliente)
                .FirstOrDefaultAsync(m => m.ClienteCorreoId == id);
            if (clienteCorreo == null)
            {
                return NotFound();
            }

            return View(clienteCorreo);
        }

        // GET: ClienteCorreos/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: ClienteCorreos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClienteCorreoId,ClienteId,Correo,EsPrincipal,EsVerificado,FechaVerificacion,FechaAlta")] ClienteCorreo clienteCorreo)
        {
            ModelState.Remove("Cliente");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(clienteCorreo);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(clienteCorreo);
            return View(clienteCorreo);
        }

        // GET: ClienteCorreos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteCorreo = await _context.ClienteCorreo.FindAsync(id);
            if (clienteCorreo == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(clienteCorreo);
            return View(clienteCorreo);
        }

        // POST: ClienteCorreos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClienteCorreoId,ClienteId,Correo,EsPrincipal,EsVerificado,FechaVerificacion,FechaAlta")] ClienteCorreo clienteCorreo)
        {
            if (id != clienteCorreo.ClienteCorreoId)
            {
                return NotFound();
            }

            ModelState.Remove("Cliente");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(clienteCorreo);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteCorreoExists(clienteCorreo.ClienteCorreoId))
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

            await CargarListasDesplegablesAsync(clienteCorreo);
            return View(clienteCorreo);
        }

        // GET: ClienteCorreos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteCorreo = await _context.ClienteCorreo.AsNoTracking()
                .Include(x => x.Cliente)
                .FirstOrDefaultAsync(m => m.ClienteCorreoId == id);
            if (clienteCorreo == null)
            {
                return NotFound();
            }

            return View(clienteCorreo);
        }

        // POST: ClienteCorreos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var clienteCorreo = await _context.ClienteCorreo.FindAsync(id);
            if (clienteCorreo != null)
            {
                try
                {
                    _context.ClienteCorreo.Remove(clienteCorreo);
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

        private bool ClienteCorreoExists(int id)
        {
            return _context.ClienteCorreo.Any(e => e.ClienteCorreoId == id);
        }

        private async Task CargarListasDesplegablesAsync(ClienteCorreo? modelo = null)
        {
            ViewData["ClienteId"] = await _lookup.CrearSelectListAsync("Cliente", modelo?.ClienteId);
        }
    }
}
