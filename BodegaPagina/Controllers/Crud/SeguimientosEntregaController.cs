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
    public class SeguimientosEntregaController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public SeguimientosEntregaController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: SeguimientosEntrega
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.SeguimientoEntrega.AsNoTracking().Include(x => x.Entrega).Include(x => x.EstadoPedido).Include(x => x.Repartidor).Include(x => x.UsuarioSistema);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "SeguimientoEntregaId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: SeguimientosEntrega/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seguimientoEntrega = await _context.SeguimientoEntrega.AsNoTracking()
                .Include(x => x.Entrega)
                .Include(x => x.EstadoPedido)
                .Include(x => x.Repartidor)
                .Include(x => x.UsuarioSistema)
                .FirstOrDefaultAsync(m => m.SeguimientoEntregaId == id);
            if (seguimientoEntrega == null)
            {
                return NotFound();
            }

            return View(seguimientoEntrega);
        }

        // GET: SeguimientosEntrega/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: SeguimientosEntrega/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SeguimientoEntregaId,EntregaId,EstadoPedidoId,FechaEvento,RepartidorId,UsuarioSistemaId,Latitud,Longitud,Descripcion")] SeguimientoEntrega seguimientoEntrega)
        {
            ModelState.Remove("Entrega");
            ModelState.Remove("EstadoPedido");
            ModelState.Remove("Repartidor");
            ModelState.Remove("UsuarioSistema");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(seguimientoEntrega);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(seguimientoEntrega);
            return View(seguimientoEntrega);
        }

        // GET: SeguimientosEntrega/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seguimientoEntrega = await _context.SeguimientoEntrega.FindAsync(id);
            if (seguimientoEntrega == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(seguimientoEntrega);
            return View(seguimientoEntrega);
        }

        // POST: SeguimientosEntrega/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SeguimientoEntregaId,EntregaId,EstadoPedidoId,FechaEvento,RepartidorId,UsuarioSistemaId,Latitud,Longitud,Descripcion")] SeguimientoEntrega seguimientoEntrega)
        {
            if (id != seguimientoEntrega.SeguimientoEntregaId)
            {
                return NotFound();
            }

            ModelState.Remove("Entrega");
            ModelState.Remove("EstadoPedido");
            ModelState.Remove("Repartidor");
            ModelState.Remove("UsuarioSistema");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(seguimientoEntrega);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SeguimientoEntregaExists(seguimientoEntrega.SeguimientoEntregaId))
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

            await CargarListasDesplegablesAsync(seguimientoEntrega);
            return View(seguimientoEntrega);
        }

        // GET: SeguimientosEntrega/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var seguimientoEntrega = await _context.SeguimientoEntrega.AsNoTracking()
                .Include(x => x.Entrega)
                .Include(x => x.EstadoPedido)
                .Include(x => x.Repartidor)
                .Include(x => x.UsuarioSistema)
                .FirstOrDefaultAsync(m => m.SeguimientoEntregaId == id);
            if (seguimientoEntrega == null)
            {
                return NotFound();
            }

            return View(seguimientoEntrega);
        }

        // POST: SeguimientosEntrega/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var seguimientoEntrega = await _context.SeguimientoEntrega.FindAsync(id);
            if (seguimientoEntrega != null)
            {
                try
                {
                    _context.SeguimientoEntrega.Remove(seguimientoEntrega);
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

        private bool SeguimientoEntregaExists(int id)
        {
            return _context.SeguimientoEntrega.Any(e => e.SeguimientoEntregaId == id);
        }

        private async Task CargarListasDesplegablesAsync(SeguimientoEntrega? modelo = null)
        {
            ViewData["EntregaId"] = await _lookup.CrearSelectListAsync("Entrega", modelo?.EntregaId);
            ViewData["EstadoPedidoId"] = await _lookup.CrearSelectListAsync("EstadoPedido", modelo?.EstadoPedidoId);
            ViewData["RepartidorId"] = await _lookup.CrearSelectListAsync("Repartidor", modelo?.RepartidorId);
            ViewData["UsuarioSistemaId"] = await _lookup.CrearSelectListAsync("UsuarioSistema", modelo?.UsuarioSistemaId);
        }
    }
}
