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
    public class BitacorasAuditoriaController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public BitacorasAuditoriaController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: BitacorasAuditoria
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.BitacoraAuditoria.AsNoTracking().Include(x => x.UsuarioSistema);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "BitacoraAuditoriaId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: BitacorasAuditoria/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bitacoraAuditoria = await _context.BitacoraAuditoria.AsNoTracking()
                .Include(x => x.UsuarioSistema)
                .FirstOrDefaultAsync(m => m.BitacoraAuditoriaId == id);
            if (bitacoraAuditoria == null)
            {
                return NotFound();
            }

            return View(bitacoraAuditoria);
        }

        // GET: BitacorasAuditoria/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: BitacorasAuditoria/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BitacoraAuditoriaId,UsuarioSistemaId,FechaEvento,TipoEvento,TablaAfectada,RegistroId,Resultado,DireccionIp,AgenteUsuario,DatosAntes,DatosDespues")] BitacoraAuditoria bitacoraAuditoria)
        {
            ModelState.Remove("UsuarioSistema");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(bitacoraAuditoria);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(bitacoraAuditoria);
            return View(bitacoraAuditoria);
        }

        // GET: BitacorasAuditoria/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bitacoraAuditoria = await _context.BitacoraAuditoria.FindAsync(id);
            if (bitacoraAuditoria == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(bitacoraAuditoria);
            return View(bitacoraAuditoria);
        }

        // POST: BitacorasAuditoria/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BitacoraAuditoriaId,UsuarioSistemaId,FechaEvento,TipoEvento,TablaAfectada,RegistroId,Resultado,DireccionIp,AgenteUsuario,DatosAntes,DatosDespues")] BitacoraAuditoria bitacoraAuditoria)
        {
            if (id != bitacoraAuditoria.BitacoraAuditoriaId)
            {
                return NotFound();
            }

            ModelState.Remove("UsuarioSistema");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bitacoraAuditoria);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BitacoraAuditoriaExists(bitacoraAuditoria.BitacoraAuditoriaId))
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

            await CargarListasDesplegablesAsync(bitacoraAuditoria);
            return View(bitacoraAuditoria);
        }

        // GET: BitacorasAuditoria/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bitacoraAuditoria = await _context.BitacoraAuditoria.AsNoTracking()
                .Include(x => x.UsuarioSistema)
                .FirstOrDefaultAsync(m => m.BitacoraAuditoriaId == id);
            if (bitacoraAuditoria == null)
            {
                return NotFound();
            }

            return View(bitacoraAuditoria);
        }

        // POST: BitacorasAuditoria/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bitacoraAuditoria = await _context.BitacoraAuditoria.FindAsync(id);
            if (bitacoraAuditoria != null)
            {
                try
                {
                    _context.BitacoraAuditoria.Remove(bitacoraAuditoria);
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

        private bool BitacoraAuditoriaExists(int id)
        {
            return _context.BitacoraAuditoria.Any(e => e.BitacoraAuditoriaId == id);
        }

        private async Task CargarListasDesplegablesAsync(BitacoraAuditoria? modelo = null)
        {
            ViewData["UsuarioSistemaId"] = await _lookup.CrearSelectListAsync("UsuarioSistema", modelo?.UsuarioSistemaId);
        }
    }
}
