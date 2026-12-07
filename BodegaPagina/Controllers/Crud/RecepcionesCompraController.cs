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
    public class RecepcionesCompraController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public RecepcionesCompraController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: RecepcionesCompra
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.RecepcionCompra.AsNoTracking().Include(x => x.Almacen).Include(x => x.OrdenCompra).Include(x => x.RecibidoPorEmpleado);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "RecepcionCompraId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: RecepcionesCompra/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recepcionCompra = await _context.RecepcionCompra.AsNoTracking()
                .Include(x => x.Almacen)
                .Include(x => x.OrdenCompra)
                .Include(x => x.RecibidoPorEmpleado)
                .FirstOrDefaultAsync(m => m.RecepcionCompraId == id);
            if (recepcionCompra == null)
            {
                return NotFound();
            }

            return View(recepcionCompra);
        }

        // GET: RecepcionesCompra/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: RecepcionesCompra/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RecepcionCompraId,OrdenCompraId,AlmacenId,NumeroRecepcion,FechaRecepcion,RecibidoPorEmpleadoId,NumeroRemisionProveedor,Estado,Observaciones")] RecepcionCompra recepcionCompra)
        {
            ModelState.Remove("Almacen");
            ModelState.Remove("OrdenCompra");
            ModelState.Remove("RecibidoPorEmpleado");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(recepcionCompra);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(recepcionCompra);
            return View(recepcionCompra);
        }

        // GET: RecepcionesCompra/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recepcionCompra = await _context.RecepcionCompra.FindAsync(id);
            if (recepcionCompra == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(recepcionCompra);
            return View(recepcionCompra);
        }

        // POST: RecepcionesCompra/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RecepcionCompraId,OrdenCompraId,AlmacenId,NumeroRecepcion,FechaRecepcion,RecibidoPorEmpleadoId,NumeroRemisionProveedor,Estado,Observaciones")] RecepcionCompra recepcionCompra)
        {
            if (id != recepcionCompra.RecepcionCompraId)
            {
                return NotFound();
            }

            ModelState.Remove("Almacen");
            ModelState.Remove("OrdenCompra");
            ModelState.Remove("RecibidoPorEmpleado");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(recepcionCompra);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecepcionCompraExists(recepcionCompra.RecepcionCompraId))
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

            await CargarListasDesplegablesAsync(recepcionCompra);
            return View(recepcionCompra);
        }

        // GET: RecepcionesCompra/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recepcionCompra = await _context.RecepcionCompra.AsNoTracking()
                .Include(x => x.Almacen)
                .Include(x => x.OrdenCompra)
                .Include(x => x.RecibidoPorEmpleado)
                .FirstOrDefaultAsync(m => m.RecepcionCompraId == id);
            if (recepcionCompra == null)
            {
                return NotFound();
            }

            return View(recepcionCompra);
        }

        // POST: RecepcionesCompra/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recepcionCompra = await _context.RecepcionCompra.FindAsync(id);
            if (recepcionCompra != null)
            {
                try
                {
                    _context.RecepcionCompra.Remove(recepcionCompra);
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

        private bool RecepcionCompraExists(int id)
        {
            return _context.RecepcionCompra.Any(e => e.RecepcionCompraId == id);
        }

        private async Task CargarListasDesplegablesAsync(RecepcionCompra? modelo = null)
        {
            ViewData["AlmacenId"] = await _lookup.CrearSelectListAsync("Almacen", modelo?.AlmacenId);
            ViewData["OrdenCompraId"] = await _lookup.CrearSelectListAsync("OrdenCompra", modelo?.OrdenCompraId);
            ViewData["RecibidoPorEmpleadoId"] = await _lookup.CrearSelectListAsync("Empleado", modelo?.RecibidoPorEmpleadoId);
        }
    }
}
