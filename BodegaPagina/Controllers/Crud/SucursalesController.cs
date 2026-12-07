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
    public class SucursalesController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public SucursalesController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: Sucursales
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.Sucursal.AsNoTracking().Include(x => x.Direccion).Include(x => x.Empresa).Include(x => x.TipoSucursal).Include(x => x.ZonaOperativa);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "SucursalId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: Sucursales/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sucursal = await _context.Sucursal.AsNoTracking()
                .Include(x => x.Direccion)
                .Include(x => x.Empresa)
                .Include(x => x.TipoSucursal)
                .Include(x => x.ZonaOperativa)
                .FirstOrDefaultAsync(m => m.SucursalId == id);
            if (sucursal == null)
            {
                return NotFound();
            }

            return View(sucursal);
        }

        // GET: Sucursales/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: Sucursales/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SucursalId,EmpresaId,TipoSucursalId,ZonaOperativaId,DireccionId,CodigoSucursal,Nombre,Telefono,FechaApertura,FechaCierre,Activa,FechaAlta")] Sucursal sucursal)
        {
            ModelState.Remove("Direccion");
            ModelState.Remove("Empresa");
            ModelState.Remove("TipoSucursal");
            ModelState.Remove("ZonaOperativa");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(sucursal);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(sucursal);
            return View(sucursal);
        }

        // GET: Sucursales/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sucursal = await _context.Sucursal.FindAsync(id);
            if (sucursal == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(sucursal);
            return View(sucursal);
        }

        // POST: Sucursales/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SucursalId,EmpresaId,TipoSucursalId,ZonaOperativaId,DireccionId,CodigoSucursal,Nombre,Telefono,FechaApertura,FechaCierre,Activa,FechaAlta")] Sucursal sucursal)
        {
            if (id != sucursal.SucursalId)
            {
                return NotFound();
            }

            ModelState.Remove("Direccion");
            ModelState.Remove("Empresa");
            ModelState.Remove("TipoSucursal");
            ModelState.Remove("ZonaOperativa");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sucursal);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SucursalExists(sucursal.SucursalId))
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

            await CargarListasDesplegablesAsync(sucursal);
            return View(sucursal);
        }

        // GET: Sucursales/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sucursal = await _context.Sucursal.AsNoTracking()
                .Include(x => x.Direccion)
                .Include(x => x.Empresa)
                .Include(x => x.TipoSucursal)
                .Include(x => x.ZonaOperativa)
                .FirstOrDefaultAsync(m => m.SucursalId == id);
            if (sucursal == null)
            {
                return NotFound();
            }

            return View(sucursal);
        }

        // POST: Sucursales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sucursal = await _context.Sucursal.FindAsync(id);
            if (sucursal != null)
            {
                try
                {
                    _context.Sucursal.Remove(sucursal);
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

        private bool SucursalExists(int id)
        {
            return _context.Sucursal.Any(e => e.SucursalId == id);
        }

        private async Task CargarListasDesplegablesAsync(Sucursal? modelo = null)
        {
            ViewData["DireccionId"] = await _lookup.CrearSelectListAsync("Direccion", modelo?.DireccionId);
            ViewData["EmpresaId"] = await _lookup.CrearSelectListAsync("Empresa", modelo?.EmpresaId);
            ViewData["TipoSucursalId"] = await _lookup.CrearSelectListAsync("TipoSucursal", modelo?.TipoSucursalId);
            ViewData["ZonaOperativaId"] = await _lookup.CrearSelectListAsync("ZonaOperativa", modelo?.ZonaOperativaId);
        }
    }
}
