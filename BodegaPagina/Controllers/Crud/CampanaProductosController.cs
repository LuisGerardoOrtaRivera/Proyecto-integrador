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
    public class CampanaProductosController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public CampanaProductosController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: CampanaProductos
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.CampanaProducto.AsNoTracking().Include(x => x.CampanaPromocional).Include(x => x.Producto).Include(x => x.Promocion);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "CampanaProductoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: CampanaProductos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var campanaProducto = await _context.CampanaProducto.AsNoTracking()
                .Include(x => x.CampanaPromocional)
                .Include(x => x.Producto)
                .Include(x => x.Promocion)
                .FirstOrDefaultAsync(m => m.CampanaProductoId == id);
            if (campanaProducto == null)
            {
                return NotFound();
            }

            return View(campanaProducto);
        }

        // GET: CampanaProductos/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: CampanaProductos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CampanaProductoId,CampanaPromocionalId,ProductoId,PromocionId,PrecioOferta,DescuentoPorcentaje,LimiteUnidades,Activo")] CampanaProducto campanaProducto)
        {
            ModelState.Remove("CampanaPromocional");
            ModelState.Remove("Producto");
            ModelState.Remove("Promocion");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(campanaProducto);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(campanaProducto);
            return View(campanaProducto);
        }

        // GET: CampanaProductos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var campanaProducto = await _context.CampanaProducto.FindAsync(id);
            if (campanaProducto == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(campanaProducto);
            return View(campanaProducto);
        }

        // POST: CampanaProductos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CampanaProductoId,CampanaPromocionalId,ProductoId,PromocionId,PrecioOferta,DescuentoPorcentaje,LimiteUnidades,Activo")] CampanaProducto campanaProducto)
        {
            if (id != campanaProducto.CampanaProductoId)
            {
                return NotFound();
            }

            ModelState.Remove("CampanaPromocional");
            ModelState.Remove("Producto");
            ModelState.Remove("Promocion");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(campanaProducto);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CampanaProductoExists(campanaProducto.CampanaProductoId))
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

            await CargarListasDesplegablesAsync(campanaProducto);
            return View(campanaProducto);
        }

        // GET: CampanaProductos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var campanaProducto = await _context.CampanaProducto.AsNoTracking()
                .Include(x => x.CampanaPromocional)
                .Include(x => x.Producto)
                .Include(x => x.Promocion)
                .FirstOrDefaultAsync(m => m.CampanaProductoId == id);
            if (campanaProducto == null)
            {
                return NotFound();
            }

            return View(campanaProducto);
        }

        // POST: CampanaProductos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var campanaProducto = await _context.CampanaProducto.FindAsync(id);
            if (campanaProducto != null)
            {
                try
                {
                    _context.CampanaProducto.Remove(campanaProducto);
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

        private bool CampanaProductoExists(int id)
        {
            return _context.CampanaProducto.Any(e => e.CampanaProductoId == id);
        }

        private async Task CargarListasDesplegablesAsync(CampanaProducto? modelo = null)
        {
            ViewData["CampanaPromocionalId"] = await _lookup.CrearSelectListAsync("CampanaPromocional", modelo?.CampanaPromocionalId);
            ViewData["ProductoId"] = await _lookup.CrearSelectListAsync("Producto", modelo?.ProductoId);
            ViewData["PromocionId"] = await _lookup.CrearSelectListAsync("Promocion", modelo?.PromocionId);
        }
    }
}
