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
    public class MotivosDevolucionController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public MotivosDevolucionController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: MotivosDevolucion
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.MotivoDevolucion.AsNoTracking();
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "MotivoDevolucionId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: MotivosDevolucion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var motivoDevolucion = await _context.MotivoDevolucion.AsNoTracking()
                .FirstOrDefaultAsync(m => m.MotivoDevolucionId == id);
            if (motivoDevolucion == null)
            {
                return NotFound();
            }

            return View(motivoDevolucion);
        }

        // GET: MotivosDevolucion/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: MotivosDevolucion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MotivoDevolucionId,CodigoMotivo,Nombre,Descripcion,RequiereComentario,Activo")] MotivoDevolucion motivoDevolucion)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(motivoDevolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(motivoDevolucion);
            return View(motivoDevolucion);
        }

        // GET: MotivosDevolucion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var motivoDevolucion = await _context.MotivoDevolucion.FindAsync(id);
            if (motivoDevolucion == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(motivoDevolucion);
            return View(motivoDevolucion);
        }

        // POST: MotivosDevolucion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MotivoDevolucionId,CodigoMotivo,Nombre,Descripcion,RequiereComentario,Activo")] MotivoDevolucion motivoDevolucion)
        {
            if (id != motivoDevolucion.MotivoDevolucionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(motivoDevolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MotivoDevolucionExists(motivoDevolucion.MotivoDevolucionId))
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

            await CargarListasDesplegablesAsync(motivoDevolucion);
            return View(motivoDevolucion);
        }

        // GET: MotivosDevolucion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var motivoDevolucion = await _context.MotivoDevolucion.AsNoTracking()
                .FirstOrDefaultAsync(m => m.MotivoDevolucionId == id);
            if (motivoDevolucion == null)
            {
                return NotFound();
            }

            return View(motivoDevolucion);
        }

        // POST: MotivosDevolucion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var motivoDevolucion = await _context.MotivoDevolucion.FindAsync(id);
            if (motivoDevolucion != null)
            {
                try
                {
                    _context.MotivoDevolucion.Remove(motivoDevolucion);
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

        private bool MotivoDevolucionExists(int id)
        {
            return _context.MotivoDevolucion.Any(e => e.MotivoDevolucionId == id);
        }

        private async Task CargarListasDesplegablesAsync(MotivoDevolucion? modelo = null)
        {
        }
    }
}
