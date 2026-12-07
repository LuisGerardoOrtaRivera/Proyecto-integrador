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
    public class CuponesController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public CuponesController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: Cupones
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.Cupon.AsNoTracking().Include(x => x.CampanaPromocional);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "CuponId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: Cupones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cupon = await _context.Cupon.AsNoTracking()
                .Include(x => x.CampanaPromocional)
                .FirstOrDefaultAsync(m => m.CuponId == id);
            if (cupon == null)
            {
                return NotFound();
            }

            return View(cupon);
        }

        // GET: Cupones/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: Cupones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CuponId,CampanaPromocionalId,Codigo,Nombre,TipoBeneficio,ValorBeneficio,CompraMinima,LimiteUsosTotal,LimiteUsosPorCliente,FechaInicio,FechaFin,EsActivo")] Cupon cupon)
        {
            ModelState.Remove("CampanaPromocional");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(cupon);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(cupon);
            return View(cupon);
        }

        // GET: Cupones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cupon = await _context.Cupon.FindAsync(id);
            if (cupon == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(cupon);
            return View(cupon);
        }

        // POST: Cupones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CuponId,CampanaPromocionalId,Codigo,Nombre,TipoBeneficio,ValorBeneficio,CompraMinima,LimiteUsosTotal,LimiteUsosPorCliente,FechaInicio,FechaFin,EsActivo")] Cupon cupon)
        {
            if (id != cupon.CuponId)
            {
                return NotFound();
            }

            ModelState.Remove("CampanaPromocional");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cupon);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CuponExists(cupon.CuponId))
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

            await CargarListasDesplegablesAsync(cupon);
            return View(cupon);
        }

        // GET: Cupones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cupon = await _context.Cupon.AsNoTracking()
                .Include(x => x.CampanaPromocional)
                .FirstOrDefaultAsync(m => m.CuponId == id);
            if (cupon == null)
            {
                return NotFound();
            }

            return View(cupon);
        }

        // POST: Cupones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cupon = await _context.Cupon.FindAsync(id);
            if (cupon != null)
            {
                try
                {
                    _context.Cupon.Remove(cupon);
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

        private bool CuponExists(int id)
        {
            return _context.Cupon.Any(e => e.CuponId == id);
        }

        private async Task CargarListasDesplegablesAsync(Cupon? modelo = null)
        {
            ViewData["CampanaPromocionalId"] = await _lookup.CrearSelectListAsync("CampanaPromocional", modelo?.CampanaPromocionalId);
        }
    }
}
