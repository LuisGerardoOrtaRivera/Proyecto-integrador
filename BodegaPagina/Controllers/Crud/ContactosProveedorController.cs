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
    public class ContactosProveedorController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public ContactosProveedorController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: ContactosProveedor
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.ContactoProveedor.AsNoTracking().Include(x => x.Proveedor);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "ContactoProveedorId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: ContactosProveedor/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contactoProveedor = await _context.ContactoProveedor.AsNoTracking()
                .Include(x => x.Proveedor)
                .FirstOrDefaultAsync(m => m.ContactoProveedorId == id);
            if (contactoProveedor == null)
            {
                return NotFound();
            }

            return View(contactoProveedor);
        }

        // GET: ContactosProveedor/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: ContactosProveedor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ContactoProveedorId,ProveedorId,Nombre,Apellido,Puesto,Correo,Telefono,EsContactoPrincipal,Activo,FechaAlta")] ContactoProveedor contactoProveedor)
        {
            ModelState.Remove("Proveedor");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(contactoProveedor);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(contactoProveedor);
            return View(contactoProveedor);
        }

        // GET: ContactosProveedor/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contactoProveedor = await _context.ContactoProveedor.FindAsync(id);
            if (contactoProveedor == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(contactoProveedor);
            return View(contactoProveedor);
        }

        // POST: ContactosProveedor/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ContactoProveedorId,ProveedorId,Nombre,Apellido,Puesto,Correo,Telefono,EsContactoPrincipal,Activo,FechaAlta")] ContactoProveedor contactoProveedor)
        {
            if (id != contactoProveedor.ContactoProveedorId)
            {
                return NotFound();
            }

            ModelState.Remove("Proveedor");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contactoProveedor);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ContactoProveedorExists(contactoProveedor.ContactoProveedorId))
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

            await CargarListasDesplegablesAsync(contactoProveedor);
            return View(contactoProveedor);
        }

        // GET: ContactosProveedor/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contactoProveedor = await _context.ContactoProveedor.AsNoTracking()
                .Include(x => x.Proveedor)
                .FirstOrDefaultAsync(m => m.ContactoProveedorId == id);
            if (contactoProveedor == null)
            {
                return NotFound();
            }

            return View(contactoProveedor);
        }

        // POST: ContactosProveedor/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contactoProveedor = await _context.ContactoProveedor.FindAsync(id);
            if (contactoProveedor != null)
            {
                try
                {
                    _context.ContactoProveedor.Remove(contactoProveedor);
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

        private bool ContactoProveedorExists(int id)
        {
            return _context.ContactoProveedor.Any(e => e.ContactoProveedorId == id);
        }

        private async Task CargarListasDesplegablesAsync(ContactoProveedor? modelo = null)
        {
            ViewData["ProveedorId"] = await _lookup.CrearSelectListAsync("Proveedor", modelo?.ProveedorId);
        }
    }
}
