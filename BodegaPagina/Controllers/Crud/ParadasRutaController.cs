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
    public class ParadasRutaController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ParadasRutaController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: ParadasRuta
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.ParadaRuta.AsNoTracking().Include(x => x.Entrega).Include(x => x.RutaEntrega);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ParadaRutaId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: ParadasRuta/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paradaRuta = await _context.ParadaRuta.AsNoTracking()
                .Include(x => x.Entrega)
                .Include(x => x.RutaEntrega)
                .FirstOrDefaultAsync(m => m.ParadaRutaId == id);
            if (paradaRuta == null)
            {
                return NotFound();
            }

            return View(paradaRuta);
        }

        // GET: ParadasRuta/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: ParadasRuta/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ParadaRutaId,RutaEntregaId,EntregaId,NumeroParada,FechaHoraEstimadaLlegada,FechaHoraLlegadaReal,ResultadoParada,Observaciones")] ParadaRuta paradaRuta)
        {
            ModelState.Remove("Entrega");
            ModelState.Remove("RutaEntrega");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(paradaRuta);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(paradaRuta);
            return View(paradaRuta);
        }

        // GET: ParadasRuta/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paradaRuta = await _context.ParadaRuta.FindAsync(id);
            if (paradaRuta == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(paradaRuta);
            return View(paradaRuta);
        }

        // POST: ParadasRuta/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ParadaRutaId,RutaEntregaId,EntregaId,NumeroParada,FechaHoraEstimadaLlegada,FechaHoraLlegadaReal,ResultadoParada,Observaciones")] ParadaRuta paradaRuta)
        {
            if (id != paradaRuta.ParadaRutaId)
            {
                return NotFound();
            }

            ModelState.Remove("Entrega");
            ModelState.Remove("RutaEntrega");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(paradaRuta);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ParadaRutaExists(paradaRuta.ParadaRutaId))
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

            await CargarListasDesplegablesAsync(paradaRuta);
            return View(paradaRuta);
        }

        // GET: ParadasRuta/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var paradaRuta = await _context.ParadaRuta.AsNoTracking()
                .Include(x => x.Entrega)
                .Include(x => x.RutaEntrega)
                .FirstOrDefaultAsync(m => m.ParadaRutaId == id);
            if (paradaRuta == null)
            {
                return NotFound();
            }

            return View(paradaRuta);
        }

        // POST: ParadasRuta/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var paradaRuta = await _context.ParadaRuta.FindAsync(id);
            if (paradaRuta != null)
            {
                try
                {
                    _context.ParadaRuta.Remove(paradaRuta);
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

        private bool ParadaRutaExists(int id)
        {
            return _context.ParadaRuta.Any(e => e.ParadaRutaId == id);
        }

        private async Task CargarListasDesplegablesAsync(ParadaRuta? modelo = null)
        {
            ViewData["EntregaId"] = await _lookup.CrearSelectListAsync("Entrega", modelo?.EntregaId);
            ViewData["RutaEntregaId"] = await _lookup.CrearSelectListAsync("RutaEntrega", modelo?.RutaEntregaId);
        }
    }
}
