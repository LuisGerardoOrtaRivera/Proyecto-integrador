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
    public class MetodosReembolsoController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public MetodosReembolsoController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: MetodosReembolso
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.MetodoReembolso.AsNoTracking();
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "MetodoReembolsoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: MetodosReembolso/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var metodoReembolso = await _context.MetodoReembolso.AsNoTracking()
                .FirstOrDefaultAsync(m => m.MetodoReembolsoId == id);
            if (metodoReembolso == null)
            {
                return NotFound();
            }

            return View(metodoReembolso);
        }

        // GET: MetodosReembolso/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: MetodosReembolso/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MetodoReembolsoId,CodigoMetodo,Nombre,Descripcion,RequiereReferencia,Activo")] MetodoReembolso metodoReembolso)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(metodoReembolso);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(metodoReembolso);
            return View(metodoReembolso);
        }

        // GET: MetodosReembolso/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var metodoReembolso = await _context.MetodoReembolso.FindAsync(id);
            if (metodoReembolso == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(metodoReembolso);
            return View(metodoReembolso);
        }

        // POST: MetodosReembolso/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MetodoReembolsoId,CodigoMetodo,Nombre,Descripcion,RequiereReferencia,Activo")] MetodoReembolso metodoReembolso)
        {
            if (id != metodoReembolso.MetodoReembolsoId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(metodoReembolso);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MetodoReembolsoExists(metodoReembolso.MetodoReembolsoId))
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

            await CargarListasDesplegablesAsync(metodoReembolso);
            return View(metodoReembolso);
        }

        // GET: MetodosReembolso/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var metodoReembolso = await _context.MetodoReembolso.AsNoTracking()
                .FirstOrDefaultAsync(m => m.MetodoReembolsoId == id);
            if (metodoReembolso == null)
            {
                return NotFound();
            }

            return View(metodoReembolso);
        }

        // POST: MetodosReembolso/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var metodoReembolso = await _context.MetodoReembolso.FindAsync(id);
            if (metodoReembolso != null)
            {
                try
                {
                    _context.MetodoReembolso.Remove(metodoReembolso);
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

        private bool MetodoReembolsoExists(int id)
        {
            return _context.MetodoReembolso.Any(e => e.MetodoReembolsoId == id);
        }

        private async Task CargarListasDesplegablesAsync(MetodoReembolso? modelo = null)
        {
        }
    }
}
