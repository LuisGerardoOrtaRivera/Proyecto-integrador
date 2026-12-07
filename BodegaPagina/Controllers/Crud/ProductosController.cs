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
    public class ProductosController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ProductosController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: Productos
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.Producto.AsNoTracking().Include(x => x.Marca).Include(x => x.SubcategoriaProducto).Include(x => x.UnidadMedida).Include(x => x.UsuarioAlta);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ProductoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: Productos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Producto.AsNoTracking()
                .Include(x => x.Marca)
                .Include(x => x.SubcategoriaProducto)
                .Include(x => x.UnidadMedida)
                .Include(x => x.UsuarioAlta)
                .FirstOrDefaultAsync(m => m.ProductoId == id);
            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // GET: Productos/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: Productos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductoId,Sku,Nombre,Descripcion,MarcaId,UnidadMedidaId,SubcategoriaProductoId,UsuarioAltaId,EsPesable,PermiteVentaFraccionada,ControlaInventario,DiasVidaUtil,Estado,FechaAlta")] Producto producto)
        {
            ModelState.Remove("Marca");
            ModelState.Remove("SubcategoriaProducto");
            ModelState.Remove("UnidadMedida");
            ModelState.Remove("UsuarioAlta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(producto);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(producto);
            return View(producto);
        }

        // GET: Productos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Producto.FindAsync(id);
            if (producto == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(producto);
            return View(producto);
        }

        // POST: Productos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductoId,Sku,Nombre,Descripcion,MarcaId,UnidadMedidaId,SubcategoriaProductoId,UsuarioAltaId,EsPesable,PermiteVentaFraccionada,ControlaInventario,DiasVidaUtil,Estado,FechaAlta")] Producto producto)
        {
            if (id != producto.ProductoId)
            {
                return NotFound();
            }

            ModelState.Remove("Marca");
            ModelState.Remove("SubcategoriaProducto");
            ModelState.Remove("UnidadMedida");
            ModelState.Remove("UsuarioAlta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(producto);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductoExists(producto.ProductoId))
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

            await CargarListasDesplegablesAsync(producto);
            return View(producto);
        }

        // GET: Productos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.Producto.AsNoTracking()
                .Include(x => x.Marca)
                .Include(x => x.SubcategoriaProducto)
                .Include(x => x.UnidadMedida)
                .Include(x => x.UsuarioAlta)
                .FirstOrDefaultAsync(m => m.ProductoId == id);
            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // POST: Productos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Producto.FindAsync(id);
            if (producto != null)
            {
                try
                {
                    _context.Producto.Remove(producto);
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

        private bool ProductoExists(int id)
        {
            return _context.Producto.Any(e => e.ProductoId == id);
        }

        private async Task CargarListasDesplegablesAsync(Producto? modelo = null)
        {
            ViewData["MarcaId"] = await _lookup.CrearSelectListAsync("Marca", modelo?.MarcaId);
            ViewData["SubcategoriaProductoId"] = await _lookup.CrearSelectListAsync("SubcategoriaProducto", modelo?.SubcategoriaProductoId);
            ViewData["UnidadMedidaId"] = await _lookup.CrearSelectListAsync("UnidadMedida", modelo?.UnidadMedidaId);
            ViewData["UsuarioAltaId"] = await _lookup.CrearSelectListAsync("UsuarioSistema", modelo?.UsuarioAltaId);
        }
    }
}
