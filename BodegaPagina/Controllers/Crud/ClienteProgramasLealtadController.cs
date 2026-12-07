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
    public class ClienteProgramasLealtadController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ClienteProgramasLealtadController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: ClienteProgramasLealtad
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.ClienteProgramaLealtad.AsNoTracking().Include(x => x.Cliente).Include(x => x.NivelLealtad).Include(x => x.ProgramaLealtad);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ClienteProgramaLealtadId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: ClienteProgramasLealtad/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteProgramaLealtad = await _context.ClienteProgramaLealtad.AsNoTracking()
                .Include(x => x.Cliente)
                .Include(x => x.NivelLealtad)
                .Include(x => x.ProgramaLealtad)
                .FirstOrDefaultAsync(m => m.ClienteProgramaLealtadId == id);
            if (clienteProgramaLealtad == null)
            {
                return NotFound();
            }

            return View(clienteProgramaLealtad);
        }

        // GET: ClienteProgramasLealtad/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: ClienteProgramasLealtad/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClienteProgramaLealtadId,ClienteId,ProgramaLealtadId,NivelLealtadId,FechaInscripcion,FechaBaja,Estado")] ClienteProgramaLealtad clienteProgramaLealtad)
        {
            ModelState.Remove("Cliente");
            ModelState.Remove("NivelLealtad");
            ModelState.Remove("ProgramaLealtad");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(clienteProgramaLealtad);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(clienteProgramaLealtad);
            return View(clienteProgramaLealtad);
        }

        // GET: ClienteProgramasLealtad/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteProgramaLealtad = await _context.ClienteProgramaLealtad.FindAsync(id);
            if (clienteProgramaLealtad == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(clienteProgramaLealtad);
            return View(clienteProgramaLealtad);
        }

        // POST: ClienteProgramasLealtad/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClienteProgramaLealtadId,ClienteId,ProgramaLealtadId,NivelLealtadId,FechaInscripcion,FechaBaja,Estado")] ClienteProgramaLealtad clienteProgramaLealtad)
        {
            if (id != clienteProgramaLealtad.ClienteProgramaLealtadId)
            {
                return NotFound();
            }

            ModelState.Remove("Cliente");
            ModelState.Remove("NivelLealtad");
            ModelState.Remove("ProgramaLealtad");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(clienteProgramaLealtad);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteProgramaLealtadExists(clienteProgramaLealtad.ClienteProgramaLealtadId))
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

            await CargarListasDesplegablesAsync(clienteProgramaLealtad);
            return View(clienteProgramaLealtad);
        }

        // GET: ClienteProgramasLealtad/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clienteProgramaLealtad = await _context.ClienteProgramaLealtad.AsNoTracking()
                .Include(x => x.Cliente)
                .Include(x => x.NivelLealtad)
                .Include(x => x.ProgramaLealtad)
                .FirstOrDefaultAsync(m => m.ClienteProgramaLealtadId == id);
            if (clienteProgramaLealtad == null)
            {
                return NotFound();
            }

            return View(clienteProgramaLealtad);
        }

        // POST: ClienteProgramasLealtad/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var clienteProgramaLealtad = await _context.ClienteProgramaLealtad.FindAsync(id);
            if (clienteProgramaLealtad != null)
            {
                try
                {
                    _context.ClienteProgramaLealtad.Remove(clienteProgramaLealtad);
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

        private bool ClienteProgramaLealtadExists(int id)
        {
            return _context.ClienteProgramaLealtad.Any(e => e.ClienteProgramaLealtadId == id);
        }

        private async Task CargarListasDesplegablesAsync(ClienteProgramaLealtad? modelo = null)
        {
            ViewData["ClienteId"] = await _lookup.CrearSelectListAsync("Cliente", modelo?.ClienteId);
            ViewData["NivelLealtadId"] = await _lookup.CrearSelectListAsync("NivelLealtad", modelo?.NivelLealtadId);
            ViewData["ProgramaLealtadId"] = await _lookup.CrearSelectListAsync("ProgramaLealtad", modelo?.ProgramaLealtadId);
        }
    }
}
