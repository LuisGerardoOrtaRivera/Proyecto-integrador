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
    public class ColoniasController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ColoniasController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: Colonias
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.Colonia.AsNoTracking().Include(x => x.CodigoPostal).Include(x => x.Municipio);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ColoniaId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: Colonias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var colonia = await _context.Colonia.AsNoTracking()
                .Include(x => x.CodigoPostal)
                .Include(x => x.Municipio)
                .FirstOrDefaultAsync(m => m.ColoniaId == id);
            if (colonia == null)
            {
                return NotFound();
            }

            return View(colonia);
        }

        // GET: Colonias/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: Colonias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ColoniaId,MunicipioId,CodigoPostalId,Nombre,TipoAsentamiento,Activa")] Colonia colonia)
        {
            ModelState.Remove("CodigoPostal");
            ModelState.Remove("Municipio");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(colonia);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(colonia);
            return View(colonia);
        }

        // GET: Colonias/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var colonia = await _context.Colonia.FindAsync(id);
            if (colonia == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(colonia);
            return View(colonia);
        }

        // POST: Colonias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ColoniaId,MunicipioId,CodigoPostalId,Nombre,TipoAsentamiento,Activa")] Colonia colonia)
        {
            if (id != colonia.ColoniaId)
            {
                return NotFound();
            }

            ModelState.Remove("CodigoPostal");
            ModelState.Remove("Municipio");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(colonia);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ColoniaExists(colonia.ColoniaId))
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

            await CargarListasDesplegablesAsync(colonia);
            return View(colonia);
        }

        // GET: Colonias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var colonia = await _context.Colonia.AsNoTracking()
                .Include(x => x.CodigoPostal)
                .Include(x => x.Municipio)
                .FirstOrDefaultAsync(m => m.ColoniaId == id);
            if (colonia == null)
            {
                return NotFound();
            }

            return View(colonia);
        }

        // POST: Colonias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var colonia = await _context.Colonia.FindAsync(id);
            if (colonia != null)
            {
                try
                {
                    _context.Colonia.Remove(colonia);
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

        private bool ColoniaExists(int id)
        {
            return _context.Colonia.Any(e => e.ColoniaId == id);
        }

        private async Task CargarListasDesplegablesAsync(Colonia? modelo = null)
        {
            ViewData["CodigoPostalId"] = await _lookup.CrearSelectListAsync("CodigoPostal", modelo?.CodigoPostalId);
            ViewData["MunicipioId"] = await _lookup.CrearSelectListAsync("Municipio", modelo?.MunicipioId);
        }
    }
}
