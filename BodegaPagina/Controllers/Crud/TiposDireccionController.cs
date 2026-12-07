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
    public class TiposDireccionController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public TiposDireccionController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: TiposDireccion
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.TipoDireccion.AsNoTracking();
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "TipoDireccionId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: TiposDireccion/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoDireccion = await _context.TipoDireccion.AsNoTracking()
                .FirstOrDefaultAsync(m => m.TipoDireccionId == id);
            if (tipoDireccion == null)
            {
                return NotFound();
            }

            return View(tipoDireccion);
        }

        // GET: TiposDireccion/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: TiposDireccion/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TipoDireccionId,CodigoTipoDireccion,Nombre,AplicaAcliente,AplicaAempleado,Activo")] TipoDireccion tipoDireccion)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(tipoDireccion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(tipoDireccion);
            return View(tipoDireccion);
        }

        // GET: TiposDireccion/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoDireccion = await _context.TipoDireccion.FindAsync(id);
            if (tipoDireccion == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(tipoDireccion);
            return View(tipoDireccion);
        }

        // POST: TiposDireccion/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TipoDireccionId,CodigoTipoDireccion,Nombre,AplicaAcliente,AplicaAempleado,Activo")] TipoDireccion tipoDireccion)
        {
            if (id != tipoDireccion.TipoDireccionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tipoDireccion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TipoDireccionExists(tipoDireccion.TipoDireccionId))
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

            await CargarListasDesplegablesAsync(tipoDireccion);
            return View(tipoDireccion);
        }

        // GET: TiposDireccion/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoDireccion = await _context.TipoDireccion.AsNoTracking()
                .FirstOrDefaultAsync(m => m.TipoDireccionId == id);
            if (tipoDireccion == null)
            {
                return NotFound();
            }

            return View(tipoDireccion);
        }

        // POST: TiposDireccion/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipoDireccion = await _context.TipoDireccion.FindAsync(id);
            if (tipoDireccion != null)
            {
                try
                {
                    _context.TipoDireccion.Remove(tipoDireccion);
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

        private bool TipoDireccionExists(int id)
        {
            return _context.TipoDireccion.Any(e => e.TipoDireccionId == id);
        }

        private async Task CargarListasDesplegablesAsync(TipoDireccion? modelo = null)
        {
        }
    }
}
