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
    public class TipoSucursalesController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public TipoSucursalesController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: TipoSucursales
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.TipoSucursal.AsNoTracking();
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "TipoSucursalId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: TipoSucursales/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoSucursal = await _context.TipoSucursal.AsNoTracking()
                .FirstOrDefaultAsync(m => m.TipoSucursalId == id);
            if (tipoSucursal == null)
            {
                return NotFound();
            }

            return View(tipoSucursal);
        }

        // GET: TipoSucursales/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: TipoSucursales/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TipoSucursalId,CodigoTipo,Nombre,Descripcion,Activo")] TipoSucursal tipoSucursal)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(tipoSucursal);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(tipoSucursal);
            return View(tipoSucursal);
        }

        // GET: TipoSucursales/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoSucursal = await _context.TipoSucursal.FindAsync(id);
            if (tipoSucursal == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(tipoSucursal);
            return View(tipoSucursal);
        }

        // POST: TipoSucursales/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TipoSucursalId,CodigoTipo,Nombre,Descripcion,Activo")] TipoSucursal tipoSucursal)
        {
            if (id != tipoSucursal.TipoSucursalId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tipoSucursal);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TipoSucursalExists(tipoSucursal.TipoSucursalId))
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

            await CargarListasDesplegablesAsync(tipoSucursal);
            return View(tipoSucursal);
        }

        // GET: TipoSucursales/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipoSucursal = await _context.TipoSucursal.AsNoTracking()
                .FirstOrDefaultAsync(m => m.TipoSucursalId == id);
            if (tipoSucursal == null)
            {
                return NotFound();
            }

            return View(tipoSucursal);
        }

        // POST: TipoSucursales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipoSucursal = await _context.TipoSucursal.FindAsync(id);
            if (tipoSucursal != null)
            {
                try
                {
                    _context.TipoSucursal.Remove(tipoSucursal);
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

        private bool TipoSucursalExists(int id)
        {
            return _context.TipoSucursal.Any(e => e.TipoSucursalId == id);
        }

        private async Task CargarListasDesplegablesAsync(TipoSucursal? modelo = null)
        {
        }
    }
}
