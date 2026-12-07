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
    public class ListasPrecioController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ListasPrecioController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: ListasPrecio
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.ListaPrecio.AsNoTracking();
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ListaPrecioId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: ListasPrecio/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var listaPrecio = await _context.ListaPrecio.AsNoTracking()
                .FirstOrDefaultAsync(m => m.ListaPrecioId == id);
            if (listaPrecio == null)
            {
                return NotFound();
            }

            return View(listaPrecio);
        }

        // GET: ListasPrecio/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: ListasPrecio/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ListaPrecioId,CodigoLista,Nombre,Descripcion,Moneda,TipoLista,VigenciaInicio,VigenciaFin,Activa,FechaCreacion")] ListaPrecio listaPrecio)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(listaPrecio);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(listaPrecio);
            return View(listaPrecio);
        }

        // GET: ListasPrecio/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var listaPrecio = await _context.ListaPrecio.FindAsync(id);
            if (listaPrecio == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(listaPrecio);
            return View(listaPrecio);
        }

        // POST: ListasPrecio/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ListaPrecioId,CodigoLista,Nombre,Descripcion,Moneda,TipoLista,VigenciaInicio,VigenciaFin,Activa,FechaCreacion")] ListaPrecio listaPrecio)
        {
            if (id != listaPrecio.ListaPrecioId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(listaPrecio);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ListaPrecioExists(listaPrecio.ListaPrecioId))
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

            await CargarListasDesplegablesAsync(listaPrecio);
            return View(listaPrecio);
        }

        // GET: ListasPrecio/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var listaPrecio = await _context.ListaPrecio.AsNoTracking()
                .FirstOrDefaultAsync(m => m.ListaPrecioId == id);
            if (listaPrecio == null)
            {
                return NotFound();
            }

            return View(listaPrecio);
        }

        // POST: ListasPrecio/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var listaPrecio = await _context.ListaPrecio.FindAsync(id);
            if (listaPrecio != null)
            {
                try
                {
                    _context.ListaPrecio.Remove(listaPrecio);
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

        private bool ListaPrecioExists(int id)
        {
            return _context.ListaPrecio.Any(e => e.ListaPrecioId == id);
        }

        private async Task CargarListasDesplegablesAsync(ListaPrecio? modelo = null)
        {
        }
    }
}
