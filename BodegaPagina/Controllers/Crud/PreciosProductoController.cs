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
    public class PreciosProductoController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public PreciosProductoController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: PreciosProducto
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.PrecioProducto.AsNoTracking().Include(x => x.ListaPrecio).Include(x => x.Producto);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "PrecioProductoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: PreciosProducto/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var precioProducto = await _context.PrecioProducto.AsNoTracking()
                .Include(x => x.ListaPrecio)
                .Include(x => x.Producto)
                .FirstOrDefaultAsync(m => m.PrecioProductoId == id);
            if (precioProducto == null)
            {
                return NotFound();
            }

            return View(precioProducto);
        }

        // GET: PreciosProducto/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: PreciosProducto/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PrecioProductoId,ListaPrecioId,ProductoId,Precio,PrecioAnterior,VigenciaInicio,VigenciaFin,EsPrecioPorPeso,Activo,FechaActualizacion")] PrecioProducto precioProducto)
        {
            ModelState.Remove("ListaPrecio");
            ModelState.Remove("Producto");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(precioProducto);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(precioProducto);
            return View(precioProducto);
        }

        // GET: PreciosProducto/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var precioProducto = await _context.PrecioProducto.FindAsync(id);
            if (precioProducto == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(precioProducto);
            return View(precioProducto);
        }

        // POST: PreciosProducto/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PrecioProductoId,ListaPrecioId,ProductoId,Precio,PrecioAnterior,VigenciaInicio,VigenciaFin,EsPrecioPorPeso,Activo,FechaActualizacion")] PrecioProducto precioProducto)
        {
            if (id != precioProducto.PrecioProductoId)
            {
                return NotFound();
            }

            ModelState.Remove("ListaPrecio");
            ModelState.Remove("Producto");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(precioProducto);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PrecioProductoExists(precioProducto.PrecioProductoId))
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

            await CargarListasDesplegablesAsync(precioProducto);
            return View(precioProducto);
        }

        // GET: PreciosProducto/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var precioProducto = await _context.PrecioProducto.AsNoTracking()
                .Include(x => x.ListaPrecio)
                .Include(x => x.Producto)
                .FirstOrDefaultAsync(m => m.PrecioProductoId == id);
            if (precioProducto == null)
            {
                return NotFound();
            }

            return View(precioProducto);
        }

        // POST: PreciosProducto/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var precioProducto = await _context.PrecioProducto.FindAsync(id);
            if (precioProducto != null)
            {
                try
                {
                    _context.PrecioProducto.Remove(precioProducto);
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

        private bool PrecioProductoExists(int id)
        {
            return _context.PrecioProducto.Any(e => e.PrecioProductoId == id);
        }

        private async Task CargarListasDesplegablesAsync(PrecioProducto? modelo = null)
        {
            ViewData["ListaPrecioId"] = await _lookup.CrearSelectListAsync("ListaPrecio", modelo?.ListaPrecioId);
            ViewData["ProductoId"] = await _lookup.CrearSelectListAsync("Producto", modelo?.ProductoId);
        }
    }
}
