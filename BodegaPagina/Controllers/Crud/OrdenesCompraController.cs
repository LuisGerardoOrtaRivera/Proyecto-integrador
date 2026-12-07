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
    public class OrdenesCompraController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public OrdenesCompraController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: OrdenesCompra
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.OrdenCompra.AsNoTracking().Include(x => x.AprobadorEmpleado).Include(x => x.Proveedor).Include(x => x.SolicitanteEmpleado).Include(x => x.Sucursal);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "OrdenCompraId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: OrdenesCompra/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordenCompra = await _context.OrdenCompra.AsNoTracking()
                .Include(x => x.AprobadorEmpleado)
                .Include(x => x.Proveedor)
                .Include(x => x.SolicitanteEmpleado)
                .Include(x => x.Sucursal)
                .FirstOrDefaultAsync(m => m.OrdenCompraId == id);
            if (ordenCompra == null)
            {
                return NotFound();
            }

            return View(ordenCompra);
        }

        // GET: OrdenesCompra/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: OrdenesCompra/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrdenCompraId,NumeroOrden,ProveedorId,SucursalId,SolicitanteEmpleadoId,AprobadorEmpleadoId,FechaOrden,FechaEntregaEsperada,Estado,Moneda,Observaciones")] OrdenCompra ordenCompra)
        {
            ModelState.Remove("AprobadorEmpleado");
            ModelState.Remove("Proveedor");
            ModelState.Remove("SolicitanteEmpleado");
            ModelState.Remove("Sucursal");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(ordenCompra);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(ordenCompra);
            return View(ordenCompra);
        }

        // GET: OrdenesCompra/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordenCompra = await _context.OrdenCompra.FindAsync(id);
            if (ordenCompra == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(ordenCompra);
            return View(ordenCompra);
        }

        // POST: OrdenesCompra/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OrdenCompraId,NumeroOrden,ProveedorId,SucursalId,SolicitanteEmpleadoId,AprobadorEmpleadoId,FechaOrden,FechaEntregaEsperada,Estado,Moneda,Observaciones")] OrdenCompra ordenCompra)
        {
            if (id != ordenCompra.OrdenCompraId)
            {
                return NotFound();
            }

            ModelState.Remove("AprobadorEmpleado");
            ModelState.Remove("Proveedor");
            ModelState.Remove("SolicitanteEmpleado");
            ModelState.Remove("Sucursal");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ordenCompra);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrdenCompraExists(ordenCompra.OrdenCompraId))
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

            await CargarListasDesplegablesAsync(ordenCompra);
            return View(ordenCompra);
        }

        // GET: OrdenesCompra/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ordenCompra = await _context.OrdenCompra.AsNoTracking()
                .Include(x => x.AprobadorEmpleado)
                .Include(x => x.Proveedor)
                .Include(x => x.SolicitanteEmpleado)
                .Include(x => x.Sucursal)
                .FirstOrDefaultAsync(m => m.OrdenCompraId == id);
            if (ordenCompra == null)
            {
                return NotFound();
            }

            return View(ordenCompra);
        }

        // POST: OrdenesCompra/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ordenCompra = await _context.OrdenCompra.FindAsync(id);
            if (ordenCompra != null)
            {
                try
                {
                    _context.OrdenCompra.Remove(ordenCompra);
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

        private bool OrdenCompraExists(int id)
        {
            return _context.OrdenCompra.Any(e => e.OrdenCompraId == id);
        }

        private async Task CargarListasDesplegablesAsync(OrdenCompra? modelo = null)
        {
            ViewData["AprobadorEmpleadoId"] = await _lookup.CrearSelectListAsync("Empleado", modelo?.AprobadorEmpleadoId);
            ViewData["ProveedorId"] = await _lookup.CrearSelectListAsync("Proveedor", modelo?.ProveedorId);
            ViewData["SolicitanteEmpleadoId"] = await _lookup.CrearSelectListAsync("Empleado", modelo?.SolicitanteEmpleadoId);
            ViewData["SucursalId"] = await _lookup.CrearSelectListAsync("Sucursal", modelo?.SucursalId);
        }
    }
}
