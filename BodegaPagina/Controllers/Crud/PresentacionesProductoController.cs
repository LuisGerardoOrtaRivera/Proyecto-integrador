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
    public class PresentacionesProductoController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public PresentacionesProductoController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: PresentacionesProducto
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.PresentacionProducto.AsNoTracking().Include(x => x.Producto).Include(x => x.UnidadMedida);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "PresentacionProductoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: PresentacionesProducto/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var presentacionProducto = await _context.PresentacionProducto.AsNoTracking()
                .Include(x => x.Producto)
                .Include(x => x.UnidadMedida)
                .FirstOrDefaultAsync(m => m.PresentacionProductoId == id);
            if (presentacionProducto == null)
            {
                return NotFound();
            }

            return View(presentacionProducto);
        }

        // GET: PresentacionesProducto/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: PresentacionesProducto/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PresentacionProductoId,ProductoId,UnidadMedidaId,CodigoPresentacion,Nombre,FactorConversion,PermiteVenta,Activa")] PresentacionProducto presentacionProducto)
        {
            ModelState.Remove("Producto");
            ModelState.Remove("UnidadMedida");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(presentacionProducto);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(presentacionProducto);
            return View(presentacionProducto);
        }

        // GET: PresentacionesProducto/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var presentacionProducto = await _context.PresentacionProducto.FindAsync(id);
            if (presentacionProducto == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(presentacionProducto);
            return View(presentacionProducto);
        }

        // POST: PresentacionesProducto/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PresentacionProductoId,ProductoId,UnidadMedidaId,CodigoPresentacion,Nombre,FactorConversion,PermiteVenta,Activa")] PresentacionProducto presentacionProducto)
        {
            if (id != presentacionProducto.PresentacionProductoId)
            {
                return NotFound();
            }

            ModelState.Remove("Producto");
            ModelState.Remove("UnidadMedida");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(presentacionProducto);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PresentacionProductoExists(presentacionProducto.PresentacionProductoId))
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

            await CargarListasDesplegablesAsync(presentacionProducto);
            return View(presentacionProducto);
        }

        // GET: PresentacionesProducto/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var presentacionProducto = await _context.PresentacionProducto.AsNoTracking()
                .Include(x => x.Producto)
                .Include(x => x.UnidadMedida)
                .FirstOrDefaultAsync(m => m.PresentacionProductoId == id);
            if (presentacionProducto == null)
            {
                return NotFound();
            }

            return View(presentacionProducto);
        }

        // POST: PresentacionesProducto/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var presentacionProducto = await _context.PresentacionProducto.FindAsync(id);
            if (presentacionProducto != null)
            {
                try
                {
                    _context.PresentacionProducto.Remove(presentacionProducto);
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

        private bool PresentacionProductoExists(int id)
        {
            return _context.PresentacionProducto.Any(e => e.PresentacionProductoId == id);
        }

        private async Task CargarListasDesplegablesAsync(PresentacionProducto? modelo = null)
        {
            ViewData["ProductoId"] = await _lookup.CrearSelectListAsync("Producto", modelo?.ProductoId);
            ViewData["UnidadMedidaId"] = await _lookup.CrearSelectListAsync("UnidadMedida", modelo?.UnidadMedidaId);
        }
    }
}
