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
    public class ZonasEntregaController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ZonasEntregaController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: ZonasEntrega
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.ZonaEntrega.AsNoTracking().Include(x => x.CodigoPostal).Include(x => x.Municipio).Include(x => x.Sucursal);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ZonaEntregaId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: ZonasEntrega/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zonaEntrega = await _context.ZonaEntrega.AsNoTracking()
                .Include(x => x.CodigoPostal)
                .Include(x => x.Municipio)
                .Include(x => x.Sucursal)
                .FirstOrDefaultAsync(m => m.ZonaEntregaId == id);
            if (zonaEntrega == null)
            {
                return NotFound();
            }

            return View(zonaEntrega);
        }

        // GET: ZonasEntrega/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: ZonasEntrega/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ZonaEntregaId,SucursalId,MunicipioId,CodigoPostalId,Nombre,TarifaEntrega,RadioMaximoKm,FechaInicio,FechaFin,Activa")] ZonaEntrega zonaEntrega)
        {
            ModelState.Remove("CodigoPostal");
            ModelState.Remove("Municipio");
            ModelState.Remove("Sucursal");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(zonaEntrega);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(zonaEntrega);
            return View(zonaEntrega);
        }

        // GET: ZonasEntrega/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zonaEntrega = await _context.ZonaEntrega.FindAsync(id);
            if (zonaEntrega == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(zonaEntrega);
            return View(zonaEntrega);
        }

        // POST: ZonasEntrega/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ZonaEntregaId,SucursalId,MunicipioId,CodigoPostalId,Nombre,TarifaEntrega,RadioMaximoKm,FechaInicio,FechaFin,Activa")] ZonaEntrega zonaEntrega)
        {
            if (id != zonaEntrega.ZonaEntregaId)
            {
                return NotFound();
            }

            ModelState.Remove("CodigoPostal");
            ModelState.Remove("Municipio");
            ModelState.Remove("Sucursal");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(zonaEntrega);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ZonaEntregaExists(zonaEntrega.ZonaEntregaId))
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

            await CargarListasDesplegablesAsync(zonaEntrega);
            return View(zonaEntrega);
        }

        // GET: ZonasEntrega/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zonaEntrega = await _context.ZonaEntrega.AsNoTracking()
                .Include(x => x.CodigoPostal)
                .Include(x => x.Municipio)
                .Include(x => x.Sucursal)
                .FirstOrDefaultAsync(m => m.ZonaEntregaId == id);
            if (zonaEntrega == null)
            {
                return NotFound();
            }

            return View(zonaEntrega);
        }

        // POST: ZonasEntrega/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var zonaEntrega = await _context.ZonaEntrega.FindAsync(id);
            if (zonaEntrega != null)
            {
                try
                {
                    _context.ZonaEntrega.Remove(zonaEntrega);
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

        private bool ZonaEntregaExists(int id)
        {
            return _context.ZonaEntrega.Any(e => e.ZonaEntregaId == id);
        }

        private async Task CargarListasDesplegablesAsync(ZonaEntrega? modelo = null)
        {
            ViewData["CodigoPostalId"] = await _lookup.CrearSelectListAsync("CodigoPostal", modelo?.CodigoPostalId);
            ViewData["MunicipioId"] = await _lookup.CrearSelectListAsync("Municipio", modelo?.MunicipioId);
            ViewData["SucursalId"] = await _lookup.CrearSelectListAsync("Sucursal", modelo?.SucursalId);
        }
    }
}
