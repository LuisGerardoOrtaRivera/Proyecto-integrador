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
    public class HistorialEstadosPedidoController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public HistorialEstadosPedidoController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: HistorialEstadosPedido
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.HistorialEstadoPedido.AsNoTracking().Include(x => x.EstadoPedido).Include(x => x.EstadoPedidoAnterior).Include(x => x.Pedido).Include(x => x.UsuarioSistema);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "HistorialEstadoPedidoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: HistorialEstadosPedido/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historialEstadoPedido = await _context.HistorialEstadoPedido.AsNoTracking()
                .Include(x => x.EstadoPedido)
                .Include(x => x.EstadoPedidoAnterior)
                .Include(x => x.Pedido)
                .Include(x => x.UsuarioSistema)
                .FirstOrDefaultAsync(m => m.HistorialEstadoPedidoId == id);
            if (historialEstadoPedido == null)
            {
                return NotFound();
            }

            return View(historialEstadoPedido);
        }

        // GET: HistorialEstadosPedido/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: HistorialEstadosPedido/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("HistorialEstadoPedidoId,PedidoId,EstadoPedidoAnteriorId,EstadoPedidoId,FechaCambio,UsuarioSistemaId,Comentario")] HistorialEstadoPedido historialEstadoPedido)
        {
            ModelState.Remove("EstadoPedido");
            ModelState.Remove("EstadoPedidoAnterior");
            ModelState.Remove("Pedido");
            ModelState.Remove("UsuarioSistema");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(historialEstadoPedido);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(historialEstadoPedido);
            return View(historialEstadoPedido);
        }

        // GET: HistorialEstadosPedido/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historialEstadoPedido = await _context.HistorialEstadoPedido.FindAsync(id);
            if (historialEstadoPedido == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(historialEstadoPedido);
            return View(historialEstadoPedido);
        }

        // POST: HistorialEstadosPedido/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("HistorialEstadoPedidoId,PedidoId,EstadoPedidoAnteriorId,EstadoPedidoId,FechaCambio,UsuarioSistemaId,Comentario")] HistorialEstadoPedido historialEstadoPedido)
        {
            if (id != historialEstadoPedido.HistorialEstadoPedidoId)
            {
                return NotFound();
            }

            ModelState.Remove("EstadoPedido");
            ModelState.Remove("EstadoPedidoAnterior");
            ModelState.Remove("Pedido");
            ModelState.Remove("UsuarioSistema");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(historialEstadoPedido);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HistorialEstadoPedidoExists(historialEstadoPedido.HistorialEstadoPedidoId))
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

            await CargarListasDesplegablesAsync(historialEstadoPedido);
            return View(historialEstadoPedido);
        }

        // GET: HistorialEstadosPedido/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historialEstadoPedido = await _context.HistorialEstadoPedido.AsNoTracking()
                .Include(x => x.EstadoPedido)
                .Include(x => x.EstadoPedidoAnterior)
                .Include(x => x.Pedido)
                .Include(x => x.UsuarioSistema)
                .FirstOrDefaultAsync(m => m.HistorialEstadoPedidoId == id);
            if (historialEstadoPedido == null)
            {
                return NotFound();
            }

            return View(historialEstadoPedido);
        }

        // POST: HistorialEstadosPedido/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var historialEstadoPedido = await _context.HistorialEstadoPedido.FindAsync(id);
            if (historialEstadoPedido != null)
            {
                try
                {
                    _context.HistorialEstadoPedido.Remove(historialEstadoPedido);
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

        private bool HistorialEstadoPedidoExists(int id)
        {
            return _context.HistorialEstadoPedido.Any(e => e.HistorialEstadoPedidoId == id);
        }

        private async Task CargarListasDesplegablesAsync(HistorialEstadoPedido? modelo = null)
        {
            ViewData["EstadoPedidoId"] = await _lookup.CrearSelectListAsync("EstadoPedido", modelo?.EstadoPedidoId);
            ViewData["EstadoPedidoAnteriorId"] = await _lookup.CrearSelectListAsync("EstadoPedido", modelo?.EstadoPedidoAnteriorId);
            ViewData["PedidoId"] = await _lookup.CrearSelectListAsync("Pedido", modelo?.PedidoId);
            ViewData["UsuarioSistemaId"] = await _lookup.CrearSelectListAsync("UsuarioSistema", modelo?.UsuarioSistemaId);
        }
    }
}
