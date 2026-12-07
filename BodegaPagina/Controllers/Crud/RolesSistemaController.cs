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
    public class RolesSistemaController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public RolesSistemaController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: RolesSistema
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.RolSistema.AsNoTracking();
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "RolSistemaId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: RolesSistema/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rolSistema = await _context.RolSistema.AsNoTracking()
                .FirstOrDefaultAsync(m => m.RolSistemaId == id);
            if (rolSistema == null)
            {
                return NotFound();
            }

            return View(rolSistema);
        }

        // GET: RolesSistema/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: RolesSistema/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RolSistemaId,CodigoRol,NombreRol,Descripcion,EsRolSistema,Activo,FechaCreacion")] RolSistema rolSistema)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(rolSistema);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(rolSistema);
            return View(rolSistema);
        }

        // GET: RolesSistema/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rolSistema = await _context.RolSistema.FindAsync(id);
            if (rolSistema == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(rolSistema);
            return View(rolSistema);
        }

        // POST: RolesSistema/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RolSistemaId,CodigoRol,NombreRol,Descripcion,EsRolSistema,Activo,FechaCreacion")] RolSistema rolSistema)
        {
            if (id != rolSistema.RolSistemaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(rolSistema);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RolSistemaExists(rolSistema.RolSistemaId))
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

            await CargarListasDesplegablesAsync(rolSistema);
            return View(rolSistema);
        }

        // GET: RolesSistema/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rolSistema = await _context.RolSistema.AsNoTracking()
                .FirstOrDefaultAsync(m => m.RolSistemaId == id);
            if (rolSistema == null)
            {
                return NotFound();
            }

            return View(rolSistema);
        }

        // POST: RolesSistema/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rolSistema = await _context.RolSistema.FindAsync(id);
            if (rolSistema != null)
            {
                try
                {
                    _context.RolSistema.Remove(rolSistema);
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

        private bool RolSistemaExists(int id)
        {
            return _context.RolSistema.Any(e => e.RolSistemaId == id);
        }

        private async Task CargarListasDesplegablesAsync(RolSistema? modelo = null)
        {
        }
    }
}
