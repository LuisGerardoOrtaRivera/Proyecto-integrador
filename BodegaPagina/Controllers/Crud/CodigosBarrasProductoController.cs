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
    public class CodigosBarrasProductoController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public CodigosBarrasProductoController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: CodigosBarrasProducto
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.CodigoBarrasProducto.AsNoTracking().Include(x => x.Producto);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "CodigoBarrasProductoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: CodigosBarrasProducto/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var codigoBarrasProducto = await _context.CodigoBarrasProducto.AsNoTracking()
                .Include(x => x.Producto)
                .FirstOrDefaultAsync(m => m.CodigoBarrasProductoId == id);
            if (codigoBarrasProducto == null)
            {
                return NotFound();
            }

            return View(codigoBarrasProducto);
        }

        // GET: CodigosBarrasProducto/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: CodigosBarrasProducto/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CodigoBarrasProductoId,ProductoId,CodigoBarras,TipoCodigo,FechaInicioVigencia,FechaFinVigencia,Activo")] CodigoBarrasProducto codigoBarrasProducto)
        {
            ModelState.Remove("Producto");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(codigoBarrasProducto);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(codigoBarrasProducto);
            return View(codigoBarrasProducto);
        }

        // GET: CodigosBarrasProducto/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var codigoBarrasProducto = await _context.CodigoBarrasProducto.FindAsync(id);
            if (codigoBarrasProducto == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(codigoBarrasProducto);
            return View(codigoBarrasProducto);
        }

        // POST: CodigosBarrasProducto/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CodigoBarrasProductoId,ProductoId,CodigoBarras,TipoCodigo,FechaInicioVigencia,FechaFinVigencia,Activo")] CodigoBarrasProducto codigoBarrasProducto)
        {
            if (id != codigoBarrasProducto.CodigoBarrasProductoId)
            {
                return NotFound();
            }

            ModelState.Remove("Producto");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(codigoBarrasProducto);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CodigoBarrasProductoExists(codigoBarrasProducto.CodigoBarrasProductoId))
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

            await CargarListasDesplegablesAsync(codigoBarrasProducto);
            return View(codigoBarrasProducto);
        }

        // GET: CodigosBarrasProducto/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var codigoBarrasProducto = await _context.CodigoBarrasProducto.AsNoTracking()
                .Include(x => x.Producto)
                .FirstOrDefaultAsync(m => m.CodigoBarrasProductoId == id);
            if (codigoBarrasProducto == null)
            {
                return NotFound();
            }

            return View(codigoBarrasProducto);
        }

        // POST: CodigosBarrasProducto/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var codigoBarrasProducto = await _context.CodigoBarrasProducto.FindAsync(id);
            if (codigoBarrasProducto != null)
            {
                try
                {
                    _context.CodigoBarrasProducto.Remove(codigoBarrasProducto);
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

        private bool CodigoBarrasProductoExists(int id)
        {
            return _context.CodigoBarrasProducto.Any(e => e.CodigoBarrasProductoId == id);
        }

        private async Task CargarListasDesplegablesAsync(CodigoBarrasProducto? modelo = null)
        {
            ViewData["ProductoId"] = await _lookup.CrearSelectListAsync("Producto", modelo?.ProductoId);
        }
    }
}
