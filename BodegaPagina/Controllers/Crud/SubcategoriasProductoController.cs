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
    public class SubcategoriasProductoController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public SubcategoriasProductoController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: SubcategoriasProducto
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.SubcategoriaProducto.AsNoTracking().Include(x => x.CategoriaProducto);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "SubcategoriaProductoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: SubcategoriasProducto/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subcategoriaProducto = await _context.SubcategoriaProducto.AsNoTracking()
                .Include(x => x.CategoriaProducto)
                .FirstOrDefaultAsync(m => m.SubcategoriaProductoId == id);
            if (subcategoriaProducto == null)
            {
                return NotFound();
            }

            return View(subcategoriaProducto);
        }

        // GET: SubcategoriasProducto/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: SubcategoriasProducto/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SubcategoriaProductoId,CategoriaProductoId,CodigoSubcategoria,Nombre,Descripcion,Activo")] SubcategoriaProducto subcategoriaProducto)
        {
            ModelState.Remove("CategoriaProducto");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(subcategoriaProducto);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(subcategoriaProducto);
            return View(subcategoriaProducto);
        }

        // GET: SubcategoriasProducto/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subcategoriaProducto = await _context.SubcategoriaProducto.FindAsync(id);
            if (subcategoriaProducto == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(subcategoriaProducto);
            return View(subcategoriaProducto);
        }

        // POST: SubcategoriasProducto/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SubcategoriaProductoId,CategoriaProductoId,CodigoSubcategoria,Nombre,Descripcion,Activo")] SubcategoriaProducto subcategoriaProducto)
        {
            if (id != subcategoriaProducto.SubcategoriaProductoId)
            {
                return NotFound();
            }

            ModelState.Remove("CategoriaProducto");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(subcategoriaProducto);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SubcategoriaProductoExists(subcategoriaProducto.SubcategoriaProductoId))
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

            await CargarListasDesplegablesAsync(subcategoriaProducto);
            return View(subcategoriaProducto);
        }

        // GET: SubcategoriasProducto/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var subcategoriaProducto = await _context.SubcategoriaProducto.AsNoTracking()
                .Include(x => x.CategoriaProducto)
                .FirstOrDefaultAsync(m => m.SubcategoriaProductoId == id);
            if (subcategoriaProducto == null)
            {
                return NotFound();
            }

            return View(subcategoriaProducto);
        }

        // POST: SubcategoriasProducto/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var subcategoriaProducto = await _context.SubcategoriaProducto.FindAsync(id);
            if (subcategoriaProducto != null)
            {
                try
                {
                    _context.SubcategoriaProducto.Remove(subcategoriaProducto);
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

        private bool SubcategoriaProductoExists(int id)
        {
            return _context.SubcategoriaProducto.Any(e => e.SubcategoriaProductoId == id);
        }

        private async Task CargarListasDesplegablesAsync(SubcategoriaProducto? modelo = null)
        {
            ViewData["CategoriaProductoId"] = await _lookup.CrearSelectListAsync("CategoriaProducto", modelo?.CategoriaProductoId);
        }
    }
}
