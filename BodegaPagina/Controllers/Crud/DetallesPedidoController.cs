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
    public class DetallesPedidoController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public DetallesPedidoController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: DetallesPedido
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.DetallePedido.AsNoTracking().Include(x => x.Pedido).Include(x => x.Producto).Include(x => x.UnidadMedida);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "DetallePedidoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: DetallesPedido/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detallePedido = await _context.DetallePedido.AsNoTracking()
                .Include(x => x.Pedido)
                .Include(x => x.Producto)
                .Include(x => x.UnidadMedida)
                .FirstOrDefaultAsync(m => m.DetallePedidoId == id);
            if (detallePedido == null)
            {
                return NotFound();
            }

            return View(detallePedido);
        }

        // GET: DetallesPedido/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: DetallesPedido/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DetallePedidoId,PedidoId,ProductoId,UnidadMedidaId,NumeroLinea,Cantidad,PrecioUnitario,DescuentoImporte,ImpuestoImporte,TotalLinea,Nota")] DetallePedido detallePedido)
        {
            ModelState.Remove("Pedido");
            ModelState.Remove("Producto");
            ModelState.Remove("UnidadMedida");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(detallePedido);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(detallePedido);
            return View(detallePedido);
        }

        // GET: DetallesPedido/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detallePedido = await _context.DetallePedido.FindAsync(id);
            if (detallePedido == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(detallePedido);
            return View(detallePedido);
        }

        // POST: DetallesPedido/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DetallePedidoId,PedidoId,ProductoId,UnidadMedidaId,NumeroLinea,Cantidad,PrecioUnitario,DescuentoImporte,ImpuestoImporte,TotalLinea,Nota")] DetallePedido detallePedido)
        {
            if (id != detallePedido.DetallePedidoId)
            {
                return NotFound();
            }

            ModelState.Remove("Pedido");
            ModelState.Remove("Producto");
            ModelState.Remove("UnidadMedida");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detallePedido);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetallePedidoExists(detallePedido.DetallePedidoId))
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

            await CargarListasDesplegablesAsync(detallePedido);
            return View(detallePedido);
        }

        // GET: DetallesPedido/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detallePedido = await _context.DetallePedido.AsNoTracking()
                .Include(x => x.Pedido)
                .Include(x => x.Producto)
                .Include(x => x.UnidadMedida)
                .FirstOrDefaultAsync(m => m.DetallePedidoId == id);
            if (detallePedido == null)
            {
                return NotFound();
            }

            return View(detallePedido);
        }

        // POST: DetallesPedido/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detallePedido = await _context.DetallePedido.FindAsync(id);
            if (detallePedido != null)
            {
                try
                {
                    _context.DetallePedido.Remove(detallePedido);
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

        private bool DetallePedidoExists(int id)
        {
            return _context.DetallePedido.Any(e => e.DetallePedidoId == id);
        }

        private async Task CargarListasDesplegablesAsync(DetallePedido? modelo = null)
        {
            ViewData["PedidoId"] = await _lookup.CrearSelectListAsync("Pedido", modelo?.PedidoId);
            ViewData["ProductoId"] = await _lookup.CrearSelectListAsync("Producto", modelo?.ProductoId);
            ViewData["UnidadMedidaId"] = await _lookup.CrearSelectListAsync("UnidadMedida", modelo?.UnidadMedidaId);
        }
    }
}
