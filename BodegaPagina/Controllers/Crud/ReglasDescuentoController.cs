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
    public class ReglasDescuentoController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ReglasDescuentoController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: ReglasDescuento
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.ReglaDescuento.AsNoTracking();
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ReglaDescuentoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: ReglasDescuento/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reglaDescuento = await _context.ReglaDescuento.AsNoTracking()
                .FirstOrDefaultAsync(m => m.ReglaDescuentoId == id);
            if (reglaDescuento == null)
            {
                return NotFound();
            }

            return View(reglaDescuento);
        }

        // GET: ReglasDescuento/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: ReglasDescuento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ReglaDescuentoId,CodigoRegla,Nombre,TipoRegla,ValorDescuento,CompraMinima,DescuentoMaximo,Activa")] ReglaDescuento reglaDescuento)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(reglaDescuento);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(reglaDescuento);
            return View(reglaDescuento);
        }

        // GET: ReglasDescuento/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reglaDescuento = await _context.ReglaDescuento.FindAsync(id);
            if (reglaDescuento == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(reglaDescuento);
            return View(reglaDescuento);
        }

        // POST: ReglasDescuento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ReglaDescuentoId,CodigoRegla,Nombre,TipoRegla,ValorDescuento,CompraMinima,DescuentoMaximo,Activa")] ReglaDescuento reglaDescuento)
        {
            if (id != reglaDescuento.ReglaDescuentoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reglaDescuento);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReglaDescuentoExists(reglaDescuento.ReglaDescuentoId))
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

            await CargarListasDesplegablesAsync(reglaDescuento);
            return View(reglaDescuento);
        }

        // GET: ReglasDescuento/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reglaDescuento = await _context.ReglaDescuento.AsNoTracking()
                .FirstOrDefaultAsync(m => m.ReglaDescuentoId == id);
            if (reglaDescuento == null)
            {
                return NotFound();
            }

            return View(reglaDescuento);
        }

        // POST: ReglasDescuento/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reglaDescuento = await _context.ReglaDescuento.FindAsync(id);
            if (reglaDescuento != null)
            {
                try
                {
                    _context.ReglaDescuento.Remove(reglaDescuento);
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

        private bool ReglaDescuentoExists(int id)
        {
            return _context.ReglaDescuento.Any(e => e.ReglaDescuentoId == id);
        }

        private async Task CargarListasDesplegablesAsync(ReglaDescuento? modelo = null)
        {
        }
    }
}
