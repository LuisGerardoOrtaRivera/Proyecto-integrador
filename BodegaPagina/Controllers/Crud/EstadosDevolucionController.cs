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
    public class EstadosDevolucionController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public EstadosDevolucionController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: EstadosDevolucion
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.EstadoDevolucion.AsNoTracking();
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "EstadoDevolucionId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: EstadosDevolucion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estadoDevolucion = await _context.EstadoDevolucion.AsNoTracking()
                .FirstOrDefaultAsync(m => m.EstadoDevolucionId == id);
            if (estadoDevolucion == null)
            {
                return NotFound();
            }

            return View(estadoDevolucion);
        }

        // GET: EstadosDevolucion/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: EstadosDevolucion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EstadoDevolucionId,CodigoEstado,Nombre,EsFinal,Activo")] EstadoDevolucion estadoDevolucion)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(estadoDevolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(estadoDevolucion);
            return View(estadoDevolucion);
        }

        // GET: EstadosDevolucion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estadoDevolucion = await _context.EstadoDevolucion.FindAsync(id);
            if (estadoDevolucion == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(estadoDevolucion);
            return View(estadoDevolucion);
        }

        // POST: EstadosDevolucion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EstadoDevolucionId,CodigoEstado,Nombre,EsFinal,Activo")] EstadoDevolucion estadoDevolucion)
        {
            if (id != estadoDevolucion.EstadoDevolucionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(estadoDevolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EstadoDevolucionExists(estadoDevolucion.EstadoDevolucionId))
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

            await CargarListasDesplegablesAsync(estadoDevolucion);
            return View(estadoDevolucion);
        }

        // GET: EstadosDevolucion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var estadoDevolucion = await _context.EstadoDevolucion.AsNoTracking()
                .FirstOrDefaultAsync(m => m.EstadoDevolucionId == id);
            if (estadoDevolucion == null)
            {
                return NotFound();
            }

            return View(estadoDevolucion);
        }

        // POST: EstadosDevolucion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var estadoDevolucion = await _context.EstadoDevolucion.FindAsync(id);
            if (estadoDevolucion != null)
            {
                try
                {
                    _context.EstadoDevolucion.Remove(estadoDevolucion);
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

        private bool EstadoDevolucionExists(int id)
        {
            return _context.EstadoDevolucion.Any(e => e.EstadoDevolucionId == id);
        }

        private async Task CargarListasDesplegablesAsync(EstadoDevolucion? modelo = null)
        {
        }
    }
}
