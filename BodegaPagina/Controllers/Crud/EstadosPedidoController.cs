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
    public class EstadosPedidoController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public EstadosPedidoController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: EstadosPedido
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.EstadoPedido.AsNoTracking();
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "EstadoPedidoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: EstadosPedido/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estadoPedido = await _context.EstadoPedido.AsNoTracking()
                .FirstOrDefaultAsync(m => m.EstadoPedidoId == id);
            if (estadoPedido == null)
            {
                return NotFound();
            }

            return View(estadoPedido);
        }

        // GET: EstadosPedido/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: EstadosPedido/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EstadoPedidoId,CodigoEstado,NombreEstado,Descripcion,EsFinal,EsActivo,OrdenVisual")] EstadoPedido estadoPedido)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(estadoPedido);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(estadoPedido);
            return View(estadoPedido);
        }

        // GET: EstadosPedido/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estadoPedido = await _context.EstadoPedido.FindAsync(id);
            if (estadoPedido == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(estadoPedido);
            return View(estadoPedido);
        }

        // POST: EstadosPedido/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EstadoPedidoId,CodigoEstado,NombreEstado,Descripcion,EsFinal,EsActivo,OrdenVisual")] EstadoPedido estadoPedido)
        {
            if (id != estadoPedido.EstadoPedidoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(estadoPedido);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstadoPedidoExists(estadoPedido.EstadoPedidoId))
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

            await CargarListasDesplegablesAsync(estadoPedido);
            return View(estadoPedido);
        }

        // GET: EstadosPedido/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estadoPedido = await _context.EstadoPedido.AsNoTracking()
                .FirstOrDefaultAsync(m => m.EstadoPedidoId == id);
            if (estadoPedido == null)
            {
                return NotFound();
            }

            return View(estadoPedido);
        }

        // POST: EstadosPedido/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estadoPedido = await _context.EstadoPedido.FindAsync(id);
            if (estadoPedido != null)
            {
                try
                {
                    _context.EstadoPedido.Remove(estadoPedido);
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

        private bool EstadoPedidoExists(int id)
        {
            return _context.EstadoPedido.Any(e => e.EstadoPedidoId == id);
        }

        private async Task CargarListasDesplegablesAsync(EstadoPedido? modelo = null)
        {
        }
    }
}
