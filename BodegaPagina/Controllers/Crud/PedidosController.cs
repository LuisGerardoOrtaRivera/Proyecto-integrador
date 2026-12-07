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
    public class PedidosController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public PedidosController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: Pedidos
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.Pedido.AsNoTracking().Include(x => x.Cliente).Include(x => x.Direccion).Include(x => x.EstadoPedido).Include(x => x.Sucursal).Include(x => x.Venta);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "PedidoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: Pedidos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedido.AsNoTracking()
                .Include(x => x.Cliente)
                .Include(x => x.Direccion)
                .Include(x => x.EstadoPedido)
                .Include(x => x.Sucursal)
                .Include(x => x.Venta)
                .FirstOrDefaultAsync(m => m.PedidoId == id);
            if (pedido == null)
            {
                return NotFound();
            }

            return View(pedido);
        }

        // GET: Pedidos/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: Pedidos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PedidoId,NumeroPedido,ClienteId,SucursalId,DireccionId,VentaId,EstadoPedidoId,FechaPedido,FechaProgramadaEntrega,CanalPedido,Moneda,Subtotal,DescuentoTotal,ImpuestoTotal,Total,Observaciones")] Pedido pedido)
        {
            ModelState.Remove("Cliente");
            ModelState.Remove("Direccion");
            ModelState.Remove("EstadoPedido");
            ModelState.Remove("Sucursal");
            ModelState.Remove("Venta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(pedido);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(pedido);
            return View(pedido);
        }

        // GET: Pedidos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedido.FindAsync(id);
            if (pedido == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(pedido);
            return View(pedido);
        }

        // POST: Pedidos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PedidoId,NumeroPedido,ClienteId,SucursalId,DireccionId,VentaId,EstadoPedidoId,FechaPedido,FechaProgramadaEntrega,CanalPedido,Moneda,Subtotal,DescuentoTotal,ImpuestoTotal,Total,Observaciones")] Pedido pedido)
        {
            if (id != pedido.PedidoId)
            {
                return NotFound();
            }

            ModelState.Remove("Cliente");
            ModelState.Remove("Direccion");
            ModelState.Remove("EstadoPedido");
            ModelState.Remove("Sucursal");
            ModelState.Remove("Venta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pedido);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PedidoExists(pedido.PedidoId))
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

            await CargarListasDesplegablesAsync(pedido);
            return View(pedido);
        }

        // GET: Pedidos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pedido = await _context.Pedido.AsNoTracking()
                .Include(x => x.Cliente)
                .Include(x => x.Direccion)
                .Include(x => x.EstadoPedido)
                .Include(x => x.Sucursal)
                .Include(x => x.Venta)
                .FirstOrDefaultAsync(m => m.PedidoId == id);
            if (pedido == null)
            {
                return NotFound();
            }

            return View(pedido);
        }

        // POST: Pedidos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pedido = await _context.Pedido.FindAsync(id);
            if (pedido != null)
            {
                try
                {
                    _context.Pedido.Remove(pedido);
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

        private bool PedidoExists(int id)
        {
            return _context.Pedido.Any(e => e.PedidoId == id);
        }

        private async Task CargarListasDesplegablesAsync(Pedido? modelo = null)
        {
            ViewData["ClienteId"] = await _lookup.CrearSelectListAsync("Cliente", modelo?.ClienteId);
            ViewData["DireccionId"] = await _lookup.CrearSelectListAsync("Direccion", modelo?.DireccionId);
            ViewData["EstadoPedidoId"] = await _lookup.CrearSelectListAsync("EstadoPedido", modelo?.EstadoPedidoId);
            ViewData["SucursalId"] = await _lookup.CrearSelectListAsync("Sucursal", modelo?.SucursalId);
            ViewData["VentaId"] = await _lookup.CrearSelectListAsync("Venta", modelo?.VentaId);
        }
    }
}
