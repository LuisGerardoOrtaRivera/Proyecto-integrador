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
    public class CampanasPromocionalesController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public CampanasPromocionalesController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: CampanasPromocionales
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.CampanaPromocional.AsNoTracking().Include(x => x.UsuarioSistema);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "CampanaPromocionalId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: CampanasPromocionales/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var campanaPromocional = await _context.CampanaPromocional.AsNoTracking()
                .Include(x => x.UsuarioSistema)
                .FirstOrDefaultAsync(m => m.CampanaPromocionalId == id);
            if (campanaPromocional == null)
            {
                return NotFound();
            }

            return View(campanaPromocional);
        }

        // GET: CampanasPromocionales/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: CampanasPromocionales/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CampanaPromocionalId,CodigoCampana,Nombre,Descripcion,FechaInicio,FechaFin,Estado,Presupuesto,UsuarioSistemaId,FechaCreacion")] CampanaPromocional campanaPromocional)
        {
            ModelState.Remove("UsuarioSistema");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(campanaPromocional);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(campanaPromocional);
            return View(campanaPromocional);
        }

        // GET: CampanasPromocionales/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var campanaPromocional = await _context.CampanaPromocional.FindAsync(id);
            if (campanaPromocional == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(campanaPromocional);
            return View(campanaPromocional);
        }

        // POST: CampanasPromocionales/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CampanaPromocionalId,CodigoCampana,Nombre,Descripcion,FechaInicio,FechaFin,Estado,Presupuesto,UsuarioSistemaId,FechaCreacion")] CampanaPromocional campanaPromocional)
        {
            if (id != campanaPromocional.CampanaPromocionalId)
            {
                return NotFound();
            }

            ModelState.Remove("UsuarioSistema");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(campanaPromocional);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CampanaPromocionalExists(campanaPromocional.CampanaPromocionalId))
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

            await CargarListasDesplegablesAsync(campanaPromocional);
            return View(campanaPromocional);
        }

        // GET: CampanasPromocionales/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var campanaPromocional = await _context.CampanaPromocional.AsNoTracking()
                .Include(x => x.UsuarioSistema)
                .FirstOrDefaultAsync(m => m.CampanaPromocionalId == id);
            if (campanaPromocional == null)
            {
                return NotFound();
            }

            return View(campanaPromocional);
        }

        // POST: CampanasPromocionales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var campanaPromocional = await _context.CampanaPromocional.FindAsync(id);
            if (campanaPromocional != null)
            {
                try
                {
                    _context.CampanaPromocional.Remove(campanaPromocional);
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

        private bool CampanaPromocionalExists(int id)
        {
            return _context.CampanaPromocional.Any(e => e.CampanaPromocionalId == id);
        }

        private async Task CargarListasDesplegablesAsync(CampanaPromocional? modelo = null)
        {
            ViewData["UsuarioSistemaId"] = await _lookup.CrearSelectListAsync("UsuarioSistema", modelo?.UsuarioSistemaId);
        }
    }
}
