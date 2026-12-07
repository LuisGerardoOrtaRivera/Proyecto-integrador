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
    public class SolicitudesReabastecimientoController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public SolicitudesReabastecimientoController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: SolicitudesReabastecimiento
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.SolicitudReabastecimiento.AsNoTracking().Include(x => x.Almacen).Include(x => x.SolicitadoPorEmpleado).Include(x => x.UsuarioSistema);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "SolicitudReabastecimientoId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: SolicitudesReabastecimiento/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var solicitudReabastecimiento = await _context.SolicitudReabastecimiento.AsNoTracking()
                .Include(x => x.Almacen)
                .Include(x => x.SolicitadoPorEmpleado)
                .Include(x => x.UsuarioSistema)
                .FirstOrDefaultAsync(m => m.SolicitudReabastecimientoId == id);
            if (solicitudReabastecimiento == null)
            {
                return NotFound();
            }

            return View(solicitudReabastecimiento);
        }

        // GET: SolicitudesReabastecimiento/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: SolicitudesReabastecimiento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SolicitudReabastecimientoId,Folio,AlmacenId,SolicitadoPorEmpleadoId,UsuarioSistemaId,FechaSolicitud,FechaRequerida,Prioridad,Estado,Observaciones")] SolicitudReabastecimiento solicitudReabastecimiento)
        {
            ModelState.Remove("Almacen");
            ModelState.Remove("SolicitadoPorEmpleado");
            ModelState.Remove("UsuarioSistema");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(solicitudReabastecimiento);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(solicitudReabastecimiento);
            return View(solicitudReabastecimiento);
        }

        // GET: SolicitudesReabastecimiento/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var solicitudReabastecimiento = await _context.SolicitudReabastecimiento.FindAsync(id);
            if (solicitudReabastecimiento == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(solicitudReabastecimiento);
            return View(solicitudReabastecimiento);
        }

        // POST: SolicitudesReabastecimiento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SolicitudReabastecimientoId,Folio,AlmacenId,SolicitadoPorEmpleadoId,UsuarioSistemaId,FechaSolicitud,FechaRequerida,Prioridad,Estado,Observaciones")] SolicitudReabastecimiento solicitudReabastecimiento)
        {
            if (id != solicitudReabastecimiento.SolicitudReabastecimientoId)
            {
                return NotFound();
            }

            ModelState.Remove("Almacen");
            ModelState.Remove("SolicitadoPorEmpleado");
            ModelState.Remove("UsuarioSistema");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(solicitudReabastecimiento);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SolicitudReabastecimientoExists(solicitudReabastecimiento.SolicitudReabastecimientoId))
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

            await CargarListasDesplegablesAsync(solicitudReabastecimiento);
            return View(solicitudReabastecimiento);
        }

        // GET: SolicitudesReabastecimiento/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var solicitudReabastecimiento = await _context.SolicitudReabastecimiento.AsNoTracking()
                .Include(x => x.Almacen)
                .Include(x => x.SolicitadoPorEmpleado)
                .Include(x => x.UsuarioSistema)
                .FirstOrDefaultAsync(m => m.SolicitudReabastecimientoId == id);
            if (solicitudReabastecimiento == null)
            {
                return NotFound();
            }

            return View(solicitudReabastecimiento);
        }

        // POST: SolicitudesReabastecimiento/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var solicitudReabastecimiento = await _context.SolicitudReabastecimiento.FindAsync(id);
            if (solicitudReabastecimiento != null)
            {
                try
                {
                    _context.SolicitudReabastecimiento.Remove(solicitudReabastecimiento);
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

        private bool SolicitudReabastecimientoExists(int id)
        {
            return _context.SolicitudReabastecimiento.Any(e => e.SolicitudReabastecimientoId == id);
        }

        private async Task CargarListasDesplegablesAsync(SolicitudReabastecimiento? modelo = null)
        {
            ViewData["AlmacenId"] = await _lookup.CrearSelectListAsync("Almacen", modelo?.AlmacenId);
            ViewData["SolicitadoPorEmpleadoId"] = await _lookup.CrearSelectListAsync("Empleado", modelo?.SolicitadoPorEmpleadoId);
            ViewData["UsuarioSistemaId"] = await _lookup.CrearSelectListAsync("UsuarioSistema", modelo?.UsuarioSistemaId);
        }
    }
}
