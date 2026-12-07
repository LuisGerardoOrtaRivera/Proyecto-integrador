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
    public class ProgramasLealtadController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ProgramasLealtadController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: ProgramasLealtad
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.ProgramaLealtad.AsNoTracking();
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ProgramaLealtadId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: ProgramasLealtad/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var programaLealtad = await _context.ProgramaLealtad.AsNoTracking()
                .FirstOrDefaultAsync(m => m.ProgramaLealtadId == id);
            if (programaLealtad == null)
            {
                return NotFound();
            }

            return View(programaLealtad);
        }

        // GET: ProgramasLealtad/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: ProgramasLealtad/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProgramaLealtadId,Codigo,Nombre,Descripcion,PuntosPorPeso,ValorPesoPorPunto,FechaInicio,FechaFin,EsActivo")] ProgramaLealtad programaLealtad)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(programaLealtad);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(programaLealtad);
            return View(programaLealtad);
        }

        // GET: ProgramasLealtad/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var programaLealtad = await _context.ProgramaLealtad.FindAsync(id);
            if (programaLealtad == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(programaLealtad);
            return View(programaLealtad);
        }

        // POST: ProgramasLealtad/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProgramaLealtadId,Codigo,Nombre,Descripcion,PuntosPorPeso,ValorPesoPorPunto,FechaInicio,FechaFin,EsActivo")] ProgramaLealtad programaLealtad)
        {
            if (id != programaLealtad.ProgramaLealtadId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(programaLealtad);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProgramaLealtadExists(programaLealtad.ProgramaLealtadId))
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

            await CargarListasDesplegablesAsync(programaLealtad);
            return View(programaLealtad);
        }

        // GET: ProgramasLealtad/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var programaLealtad = await _context.ProgramaLealtad.AsNoTracking()
                .FirstOrDefaultAsync(m => m.ProgramaLealtadId == id);
            if (programaLealtad == null)
            {
                return NotFound();
            }

            return View(programaLealtad);
        }

        // POST: ProgramasLealtad/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var programaLealtad = await _context.ProgramaLealtad.FindAsync(id);
            if (programaLealtad != null)
            {
                try
                {
                    _context.ProgramaLealtad.Remove(programaLealtad);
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

        private bool ProgramaLealtadExists(int id)
        {
            return _context.ProgramaLealtad.Any(e => e.ProgramaLealtadId == id);
        }

        private async Task CargarListasDesplegablesAsync(ProgramaLealtad? modelo = null)
        {
        }
    }
}
