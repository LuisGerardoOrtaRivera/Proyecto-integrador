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
    public class TiposIncidenciaController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public TiposIncidenciaController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: TiposIncidencia
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.TipoIncidencia.AsNoTracking();
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "TipoIncidenciaId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: TiposIncidencia/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoIncidencia = await _context.TipoIncidencia.AsNoTracking()
                .FirstOrDefaultAsync(m => m.TipoIncidenciaId == id);
            if (tipoIncidencia == null)
            {
                return NotFound();
            }

            return View(tipoIncidencia);
        }

        // GET: TiposIncidencia/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: TiposIncidencia/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TipoIncidenciaId,CodigoTipoIncidencia,NombreTipoIncidencia,Descripcion,PrioridadPredeterminada,TiempoObjetivoResolucionHoras,Activo")] TipoIncidencia tipoIncidencia)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(tipoIncidencia);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(tipoIncidencia);
            return View(tipoIncidencia);
        }

        // GET: TiposIncidencia/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoIncidencia = await _context.TipoIncidencia.FindAsync(id);
            if (tipoIncidencia == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(tipoIncidencia);
            return View(tipoIncidencia);
        }

        // POST: TiposIncidencia/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TipoIncidenciaId,CodigoTipoIncidencia,NombreTipoIncidencia,Descripcion,PrioridadPredeterminada,TiempoObjetivoResolucionHoras,Activo")] TipoIncidencia tipoIncidencia)
        {
            if (id != tipoIncidencia.TipoIncidenciaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tipoIncidencia);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TipoIncidenciaExists(tipoIncidencia.TipoIncidenciaId))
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

            await CargarListasDesplegablesAsync(tipoIncidencia);
            return View(tipoIncidencia);
        }

        // GET: TiposIncidencia/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoIncidencia = await _context.TipoIncidencia.AsNoTracking()
                .FirstOrDefaultAsync(m => m.TipoIncidenciaId == id);
            if (tipoIncidencia == null)
            {
                return NotFound();
            }

            return View(tipoIncidencia);
        }

        // POST: TiposIncidencia/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipoIncidencia = await _context.TipoIncidencia.FindAsync(id);
            if (tipoIncidencia != null)
            {
                try
                {
                    _context.TipoIncidencia.Remove(tipoIncidencia);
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

        private bool TipoIncidenciaExists(int id)
        {
            return _context.TipoIncidencia.Any(e => e.TipoIncidenciaId == id);
        }

        private async Task CargarListasDesplegablesAsync(TipoIncidencia? modelo = null)
        {
        }
    }
}
