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
    public class NivelesLealtadController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public NivelesLealtadController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: NivelesLealtad
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.NivelLealtad.AsNoTracking().Include(x => x.ProgramaLealtad);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "NivelLealtadId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: NivelesLealtad/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nivelLealtad = await _context.NivelLealtad.AsNoTracking()
                .Include(x => x.ProgramaLealtad)
                .FirstOrDefaultAsync(m => m.NivelLealtadId == id);
            if (nivelLealtad == null)
            {
                return NotFound();
            }

            return View(nivelLealtad);
        }

        // GET: NivelesLealtad/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: NivelesLealtad/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NivelLealtadId,ProgramaLealtadId,Codigo,Nombre,UmbralPuntos,MultiplicadorPuntos,DescuentoPorcentaje,EsActivo")] NivelLealtad nivelLealtad)
        {
            ModelState.Remove("ProgramaLealtad");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(nivelLealtad);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(nivelLealtad);
            return View(nivelLealtad);
        }

        // GET: NivelesLealtad/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nivelLealtad = await _context.NivelLealtad.FindAsync(id);
            if (nivelLealtad == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(nivelLealtad);
            return View(nivelLealtad);
        }

        // POST: NivelesLealtad/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("NivelLealtadId,ProgramaLealtadId,Codigo,Nombre,UmbralPuntos,MultiplicadorPuntos,DescuentoPorcentaje,EsActivo")] NivelLealtad nivelLealtad)
        {
            if (id != nivelLealtad.NivelLealtadId)
            {
                return NotFound();
            }

            ModelState.Remove("ProgramaLealtad");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nivelLealtad);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NivelLealtadExists(nivelLealtad.NivelLealtadId))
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

            await CargarListasDesplegablesAsync(nivelLealtad);
            return View(nivelLealtad);
        }

        // GET: NivelesLealtad/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nivelLealtad = await _context.NivelLealtad.AsNoTracking()
                .Include(x => x.ProgramaLealtad)
                .FirstOrDefaultAsync(m => m.NivelLealtadId == id);
            if (nivelLealtad == null)
            {
                return NotFound();
            }

            return View(nivelLealtad);
        }

        // POST: NivelesLealtad/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nivelLealtad = await _context.NivelLealtad.FindAsync(id);
            if (nivelLealtad != null)
            {
                try
                {
                    _context.NivelLealtad.Remove(nivelLealtad);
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

        private bool NivelLealtadExists(int id)
        {
            return _context.NivelLealtad.Any(e => e.NivelLealtadId == id);
        }

        private async Task CargarListasDesplegablesAsync(NivelLealtad? modelo = null)
        {
            ViewData["ProgramaLealtadId"] = await _lookup.CrearSelectListAsync("ProgramaLealtad", modelo?.ProgramaLealtadId);
        }
    }
}
