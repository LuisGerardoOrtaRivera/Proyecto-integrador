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
    public class DetallesOrdenCompraController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public DetallesOrdenCompraController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: DetallesOrdenCompra
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.DetalleOrdenCompra.AsNoTracking().Include(x => x.OrdenCompra).Include(x => x.Producto).Include(x => x.ProductoProveedor);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "DetalleOrdenCompraId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: DetallesOrdenCompra/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleOrdenCompra = await _context.DetalleOrdenCompra.AsNoTracking()
                .Include(x => x.OrdenCompra)
                .Include(x => x.Producto)
                .Include(x => x.ProductoProveedor)
                .FirstOrDefaultAsync(m => m.DetalleOrdenCompraId == id);
            if (detalleOrdenCompra == null)
            {
                return NotFound();
            }

            return View(detalleOrdenCompra);
        }

        // GET: DetallesOrdenCompra/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: DetallesOrdenCompra/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DetalleOrdenCompraId,OrdenCompraId,ProductoId,ProductoProveedorId,NumeroLinea,CantidadSolicitada,CostoUnitario,DescuentoPorcentaje,ImpuestoPorcentaje")] DetalleOrdenCompra detalleOrdenCompra)
        {
            ModelState.Remove("OrdenCompra");
            ModelState.Remove("Producto");
            ModelState.Remove("ProductoProveedor");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(detalleOrdenCompra);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(detalleOrdenCompra);
            return View(detalleOrdenCompra);
        }

        // GET: DetallesOrdenCompra/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleOrdenCompra = await _context.DetalleOrdenCompra.FindAsync(id);
            if (detalleOrdenCompra == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(detalleOrdenCompra);
            return View(detalleOrdenCompra);
        }

        // POST: DetallesOrdenCompra/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DetalleOrdenCompraId,OrdenCompraId,ProductoId,ProductoProveedorId,NumeroLinea,CantidadSolicitada,CostoUnitario,DescuentoPorcentaje,ImpuestoPorcentaje")] DetalleOrdenCompra detalleOrdenCompra)
        {
            if (id != detalleOrdenCompra.DetalleOrdenCompraId)
            {
                return NotFound();
            }

            ModelState.Remove("OrdenCompra");
            ModelState.Remove("Producto");
            ModelState.Remove("ProductoProveedor");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalleOrdenCompra);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetalleOrdenCompraExists(detalleOrdenCompra.DetalleOrdenCompraId))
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

            await CargarListasDesplegablesAsync(detalleOrdenCompra);
            return View(detalleOrdenCompra);
        }

        // GET: DetallesOrdenCompra/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleOrdenCompra = await _context.DetalleOrdenCompra.AsNoTracking()
                .Include(x => x.OrdenCompra)
                .Include(x => x.Producto)
                .Include(x => x.ProductoProveedor)
                .FirstOrDefaultAsync(m => m.DetalleOrdenCompraId == id);
            if (detalleOrdenCompra == null)
            {
                return NotFound();
            }

            return View(detalleOrdenCompra);
        }

        // POST: DetallesOrdenCompra/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalleOrdenCompra = await _context.DetalleOrdenCompra.FindAsync(id);
            if (detalleOrdenCompra != null)
            {
                try
                {
                    _context.DetalleOrdenCompra.Remove(detalleOrdenCompra);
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

        private bool DetalleOrdenCompraExists(int id)
        {
            return _context.DetalleOrdenCompra.Any(e => e.DetalleOrdenCompraId == id);
        }

        private async Task CargarListasDesplegablesAsync(DetalleOrdenCompra? modelo = null)
        {
            ViewData["OrdenCompraId"] = await _lookup.CrearSelectListAsync("OrdenCompra", modelo?.OrdenCompraId);
            ViewData["ProductoId"] = await _lookup.CrearSelectListAsync("Producto", modelo?.ProductoId);
            ViewData["ProductoProveedorId"] = await _lookup.CrearSelectListAsync("ProductoProveedor", modelo?.ProductoProveedorId);
        }
    }
}
