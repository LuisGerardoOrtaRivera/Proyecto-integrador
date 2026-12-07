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
    public class CodigosPostalesController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public CodigosPostalesController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: CodigosPostales
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.CodigoPostal.AsNoTracking().Include(x => x.Municipio);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "CodigoPostalId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: CodigosPostales/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var codigoPostal = await _context.CodigoPostal.AsNoTracking()
                .Include(x => x.Municipio)
                .FirstOrDefaultAsync(m => m.CodigoPostalId == id);
            if (codigoPostal == null)
            {
                return NotFound();
            }

            return View(codigoPostal);
        }

        // GET: CodigosPostales/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: CodigosPostales/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CodigoPostalId,MunicipioId,Codigo,Localidad,Activo")] CodigoPostal codigoPostal)
        {
            ModelState.Remove("Municipio");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(codigoPostal);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(codigoPostal);
            return View(codigoPostal);
        }

        // GET: CodigosPostales/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var codigoPostal = await _context.CodigoPostal.FindAsync(id);
            if (codigoPostal == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(codigoPostal);
            return View(codigoPostal);
        }

        // POST: CodigosPostales/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CodigoPostalId,MunicipioId,Codigo,Localidad,Activo")] CodigoPostal codigoPostal)
        {
            if (id != codigoPostal.CodigoPostalId)
            {
                return NotFound();
            }

            ModelState.Remove("Municipio");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(codigoPostal);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CodigoPostalExists(codigoPostal.CodigoPostalId))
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

            await CargarListasDesplegablesAsync(codigoPostal);
            return View(codigoPostal);
        }

        // GET: CodigosPostales/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var codigoPostal = await _context.CodigoPostal.AsNoTracking()
                .Include(x => x.Municipio)
                .FirstOrDefaultAsync(m => m.CodigoPostalId == id);
            if (codigoPostal == null)
            {
                return NotFound();
            }

            return View(codigoPostal);
        }

        // POST: CodigosPostales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var codigoPostal = await _context.CodigoPostal.FindAsync(id);
            if (codigoPostal != null)
            {
                try
                {
                    _context.CodigoPostal.Remove(codigoPostal);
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

        private bool CodigoPostalExists(int id)
        {
            return _context.CodigoPostal.Any(e => e.CodigoPostalId == id);
        }

        private async Task CargarListasDesplegablesAsync(CodigoPostal? modelo = null)
        {
            ViewData["MunicipioId"] = await _lookup.CrearSelectListAsync("Municipio", modelo?.MunicipioId);
        }
    }
}
