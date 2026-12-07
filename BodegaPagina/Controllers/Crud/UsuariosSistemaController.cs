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
    public class UsuariosSistemaController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public UsuariosSistemaController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: UsuariosSistema
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.UsuarioSistema.AsNoTracking().Include(x => x.Empleado);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "UsuarioSistemaId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: UsuariosSistema/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarioSistema = await _context.UsuarioSistema.AsNoTracking()
                .Include(x => x.Empleado)
                .FirstOrDefaultAsync(m => m.UsuarioSistemaId == id);
            if (usuarioSistema == null)
            {
                return NotFound();
            }

            return View(usuarioSistema);
        }

        // GET: UsuariosSistema/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: UsuariosSistema/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UsuarioSistemaId,EmpleadoId,NombreUsuario,Correo,HashContrasena,Activo,FechaCreacion,UltimoAcceso")] UsuarioSistema usuarioSistema)
        {
            ModelState.Remove("Empleado");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(usuarioSistema);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(usuarioSistema);
            return View(usuarioSistema);
        }

        // GET: UsuariosSistema/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarioSistema = await _context.UsuarioSistema.FindAsync(id);
            if (usuarioSistema == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(usuarioSistema);
            return View(usuarioSistema);
        }

        // POST: UsuariosSistema/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UsuarioSistemaId,EmpleadoId,NombreUsuario,Correo,HashContrasena,Activo,FechaCreacion,UltimoAcceso")] UsuarioSistema usuarioSistema)
        {
            if (id != usuarioSistema.UsuarioSistemaId)
            {
                return NotFound();
            }

            ModelState.Remove("Empleado");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(usuarioSistema);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioSistemaExists(usuarioSistema.UsuarioSistemaId))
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

            await CargarListasDesplegablesAsync(usuarioSistema);
            return View(usuarioSistema);
        }

        // GET: UsuariosSistema/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuarioSistema = await _context.UsuarioSistema.AsNoTracking()
                .Include(x => x.Empleado)
                .FirstOrDefaultAsync(m => m.UsuarioSistemaId == id);
            if (usuarioSistema == null)
            {
                return NotFound();
            }

            return View(usuarioSistema);
        }

        // POST: UsuariosSistema/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuarioSistema = await _context.UsuarioSistema.FindAsync(id);
            if (usuarioSistema != null)
            {
                try
                {
                    _context.UsuarioSistema.Remove(usuarioSistema);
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

        private bool UsuarioSistemaExists(int id)
        {
            return _context.UsuarioSistema.Any(e => e.UsuarioSistemaId == id);
        }

        private async Task CargarListasDesplegablesAsync(UsuarioSistema? modelo = null)
        {
            ViewData["EmpleadoId"] = await _lookup.CrearSelectListAsync("Empleado", modelo?.EmpleadoId);
        }
    }
}
