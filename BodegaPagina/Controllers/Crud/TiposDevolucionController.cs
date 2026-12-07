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
    public class TiposDevolucionController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public TiposDevolucionController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: TiposDevolucion
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.TipoDevolucion.AsNoTracking();
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "TipoDevolucionId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: TiposDevolucion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoDevolucion = await _context.TipoDevolucion.AsNoTracking()
                .FirstOrDefaultAsync(m => m.TipoDevolucionId == id);
            if (tipoDevolucion == null)
            {
                return NotFound();
            }

            return View(tipoDevolucion);
        }

        // GET: TiposDevolucion/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: TiposDevolucion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TipoDevolucionId,CodigoTipo,Nombre,Descripcion,RequiereInspeccion,Activo")] TipoDevolucion tipoDevolucion)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(tipoDevolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(tipoDevolucion);
            return View(tipoDevolucion);
        }

        // GET: TiposDevolucion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoDevolucion = await _context.TipoDevolucion.FindAsync(id);
            if (tipoDevolucion == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(tipoDevolucion);
            return View(tipoDevolucion);
        }

        // POST: TiposDevolucion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TipoDevolucionId,CodigoTipo,Nombre,Descripcion,RequiereInspeccion,Activo")] TipoDevolucion tipoDevolucion)
        {
            if (id != tipoDevolucion.TipoDevolucionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tipoDevolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TipoDevolucionExists(tipoDevolucion.TipoDevolucionId))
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

            await CargarListasDesplegablesAsync(tipoDevolucion);
            return View(tipoDevolucion);
        }

        // GET: TiposDevolucion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoDevolucion = await _context.TipoDevolucion.AsNoTracking()
                .FirstOrDefaultAsync(m => m.TipoDevolucionId == id);
            if (tipoDevolucion == null)
            {
                return NotFound();
            }

            return View(tipoDevolucion);
        }

        // POST: TiposDevolucion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipoDevolucion = await _context.TipoDevolucion.FindAsync(id);
            if (tipoDevolucion != null)
            {
                try
                {
                    _context.TipoDevolucion.Remove(tipoDevolucion);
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

        private bool TipoDevolucionExists(int id)
        {
            return _context.TipoDevolucion.Any(e => e.TipoDevolucionId == id);
        }

        private async Task CargarListasDesplegablesAsync(TipoDevolucion? modelo = null)
        {
        }
    }
}
