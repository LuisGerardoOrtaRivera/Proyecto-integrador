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
    public class ProductosProveedorController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ProductosProveedorController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: ProductosProveedor
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.ProductoProveedor.AsNoTracking().Include(x => x.Producto).Include(x => x.Proveedor);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ProductoProveedorId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: ProductosProveedor/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productoProveedor = await _context.ProductoProveedor.AsNoTracking()
                .Include(x => x.Producto)
                .Include(x => x.Proveedor)
                .FirstOrDefaultAsync(m => m.ProductoProveedorId == id);
            if (productoProveedor == null)
            {
                return NotFound();
            }

            return View(productoProveedor);
        }

        // GET: ProductosProveedor/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: ProductosProveedor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductoProveedorId,ProveedorId,ProductoId,CodigoProductoProveedor,CostoUnitario,Moneda,CantidadMinimaCompra,DiasEntrega,EsProveedorPreferido,Activo,FechaVigenciaDesde,FechaVigenciaHasta")] ProductoProveedor productoProveedor)
        {
            ModelState.Remove("Producto");
            ModelState.Remove("Proveedor");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(productoProveedor);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(productoProveedor);
            return View(productoProveedor);
        }

        // GET: ProductosProveedor/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productoProveedor = await _context.ProductoProveedor.FindAsync(id);
            if (productoProveedor == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(productoProveedor);
            return View(productoProveedor);
        }

        // POST: ProductosProveedor/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductoProveedorId,ProveedorId,ProductoId,CodigoProductoProveedor,CostoUnitario,Moneda,CantidadMinimaCompra,DiasEntrega,EsProveedorPreferido,Activo,FechaVigenciaDesde,FechaVigenciaHasta")] ProductoProveedor productoProveedor)
        {
            if (id != productoProveedor.ProductoProveedorId)
            {
                return NotFound();
            }

            ModelState.Remove("Producto");
            ModelState.Remove("Proveedor");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(productoProveedor);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductoProveedorExists(productoProveedor.ProductoProveedorId))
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

            await CargarListasDesplegablesAsync(productoProveedor);
            return View(productoProveedor);
        }

        // GET: ProductosProveedor/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productoProveedor = await _context.ProductoProveedor.AsNoTracking()
                .Include(x => x.Producto)
                .Include(x => x.Proveedor)
                .FirstOrDefaultAsync(m => m.ProductoProveedorId == id);
            if (productoProveedor == null)
            {
                return NotFound();
            }

            return View(productoProveedor);
        }

        // POST: ProductosProveedor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var productoProveedor = await _context.ProductoProveedor.FindAsync(id);
            if (productoProveedor != null)
            {
                try
                {
                    _context.ProductoProveedor.Remove(productoProveedor);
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

        private bool ProductoProveedorExists(int id)
        {
            return _context.ProductoProveedor.Any(e => e.ProductoProveedorId == id);
        }

        private async Task CargarListasDesplegablesAsync(ProductoProveedor? modelo = null)
        {
            ViewData["ProductoId"] = await _lookup.CrearSelectListAsync("Producto", modelo?.ProductoId);
            ViewData["ProveedorId"] = await _lookup.CrearSelectListAsync("Proveedor", modelo?.ProveedorId);
        }
    }
}
