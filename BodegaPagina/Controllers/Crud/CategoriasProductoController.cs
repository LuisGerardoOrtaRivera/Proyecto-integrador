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
    public class CategoriasProductoController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public CategoriasProductoController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: CategoriasProducto
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.CategoriaProducto.AsNoTracking().Include(x => x.CategoriaPadre);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "CategoriaProductoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: CategoriasProducto/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoriaProducto = await _context.CategoriaProducto.AsNoTracking()
                .Include(x => x.CategoriaPadre)
                .FirstOrDefaultAsync(m => m.CategoriaProductoId == id);
            if (categoriaProducto == null)
            {
                return NotFound();
            }

            return View(categoriaProducto);
        }

        // GET: CategoriasProducto/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: CategoriasProducto/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoriaProductoId,CategoriaPadreId,CodigoCategoria,Nombre,Descripcion,Activo")] CategoriaProducto categoriaProducto)
        {
            ModelState.Remove("CategoriaPadre");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(categoriaProducto);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(categoriaProducto);
            return View(categoriaProducto);
        }

        // GET: CategoriasProducto/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoriaProducto = await _context.CategoriaProducto.FindAsync(id);
            if (categoriaProducto == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(categoriaProducto);
            return View(categoriaProducto);
        }

        // POST: CategoriasProducto/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CategoriaProductoId,CategoriaPadreId,CodigoCategoria,Nombre,Descripcion,Activo")] CategoriaProducto categoriaProducto)
        {
            if (id != categoriaProducto.CategoriaProductoId)
            {
                return NotFound();
            }

            ModelState.Remove("CategoriaPadre");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(categoriaProducto);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoriaProductoExists(categoriaProducto.CategoriaProductoId))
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

            await CargarListasDesplegablesAsync(categoriaProducto);
            return View(categoriaProducto);
        }

        // GET: CategoriasProducto/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var categoriaProducto = await _context.CategoriaProducto.AsNoTracking()
                .Include(x => x.CategoriaPadre)
                .FirstOrDefaultAsync(m => m.CategoriaProductoId == id);
            if (categoriaProducto == null)
            {
                return NotFound();
            }

            return View(categoriaProducto);
        }

        // POST: CategoriasProducto/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categoriaProducto = await _context.CategoriaProducto.FindAsync(id);
            if (categoriaProducto != null)
            {
                try
                {
                    _context.CategoriaProducto.Remove(categoriaProducto);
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

        private bool CategoriaProductoExists(int id)
        {
            return _context.CategoriaProducto.Any(e => e.CategoriaProductoId == id);
        }

        private async Task CargarListasDesplegablesAsync(CategoriaProducto? modelo = null)
        {
            ViewData["CategoriaPadreId"] = await _lookup.CrearSelectListAsync("CategoriaProducto", modelo?.CategoriaPadreId);
        }
    }
}
