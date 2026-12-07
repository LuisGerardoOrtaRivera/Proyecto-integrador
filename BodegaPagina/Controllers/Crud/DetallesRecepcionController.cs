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
    public class DetallesRecepcionController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public DetallesRecepcionController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: DetallesRecepcion
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.DetalleRecepcion.AsNoTracking().Include(x => x.DetalleOrdenCompra).Include(x => x.RecepcionCompra);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "DetalleRecepcionId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: DetallesRecepcion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleRecepcion = await _context.DetalleRecepcion.AsNoTracking()
                .Include(x => x.DetalleOrdenCompra)
                .Include(x => x.RecepcionCompra)
                .FirstOrDefaultAsync(m => m.DetalleRecepcionId == id);
            if (detalleRecepcion == null)
            {
                return NotFound();
            }

            return View(detalleRecepcion);
        }

        // GET: DetallesRecepcion/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: DetallesRecepcion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DetalleRecepcionId,RecepcionCompraId,DetalleOrdenCompraId,ProductoId,NumeroLinea,CantidadRecibida,CantidadRechazada,Lote,FechaCaducidad")] DetalleRecepcion detalleRecepcion)
        {
            ModelState.Remove("DetalleOrdenCompra");
            ModelState.Remove("RecepcionCompra");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(detalleRecepcion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(detalleRecepcion);
            return View(detalleRecepcion);
        }

        // GET: DetallesRecepcion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleRecepcion = await _context.DetalleRecepcion.FindAsync(id);
            if (detalleRecepcion == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(detalleRecepcion);
            return View(detalleRecepcion);
        }

        // POST: DetallesRecepcion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DetalleRecepcionId,RecepcionCompraId,DetalleOrdenCompraId,ProductoId,NumeroLinea,CantidadRecibida,CantidadRechazada,Lote,FechaCaducidad")] DetalleRecepcion detalleRecepcion)
        {
            if (id != detalleRecepcion.DetalleRecepcionId)
            {
                return NotFound();
            }

            ModelState.Remove("DetalleOrdenCompra");
            ModelState.Remove("RecepcionCompra");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(detalleRecepcion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DetalleRecepcionExists(detalleRecepcion.DetalleRecepcionId))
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

            await CargarListasDesplegablesAsync(detalleRecepcion);
            return View(detalleRecepcion);
        }

        // GET: DetallesRecepcion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalleRecepcion = await _context.DetalleRecepcion.AsNoTracking()
                .Include(x => x.DetalleOrdenCompra)
                .Include(x => x.RecepcionCompra)
                .FirstOrDefaultAsync(m => m.DetalleRecepcionId == id);
            if (detalleRecepcion == null)
            {
                return NotFound();
            }

            return View(detalleRecepcion);
        }

        // POST: DetallesRecepcion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalleRecepcion = await _context.DetalleRecepcion.FindAsync(id);
            if (detalleRecepcion != null)
            {
                try
                {
                    _context.DetalleRecepcion.Remove(detalleRecepcion);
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

        private bool DetalleRecepcionExists(int id)
        {
            return _context.DetalleRecepcion.Any(e => e.DetalleRecepcionId == id);
        }

        private async Task CargarListasDesplegablesAsync(DetalleRecepcion? modelo = null)
        {
            ViewData["DetalleOrdenCompraId"] = await _lookup.CrearSelectListAsync("DetalleOrdenCompra", modelo?.DetalleOrdenCompraId);
            ViewData["RecepcionCompraId"] = await _lookup.CrearSelectListAsync("RecepcionCompra", modelo?.RecepcionCompraId);
            ViewData["ProductoId"] = await _lookup.CrearSelectListAsync("Producto", modelo?.ProductoId);
        }
    }
}
