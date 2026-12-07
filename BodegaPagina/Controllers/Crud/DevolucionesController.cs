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
    public class DevolucionesController : Controller
    {
        private readonly BodegaAurreraContext _context;
        private readonly CatalogoLookupService _lookup;

        public DevolucionesController(BodegaAurreraContext context, CatalogoLookupService lookup)
        {
            _context = context;
            _lookup = lookup;
        }

        // GET: Devoluciones
        public async Task<IActionResult> Index(string? buscar, int pagina = 1)
        {
            var query = _context.Devolucion.AsNoTracking().Include(x => x.Cliente).Include(x => x.Empleado).Include(x => x.EstadoDevolucion).Include(x => x.MotivoDevolucion).Include(x => x.Pedido).Include(x => x.Sucursal).Include(x => x.TipoDevolucion).Include(x => x.Venta);
            var (items, totalRegistros, paginaActual, totalPaginas) =
                await CrudQueryHelper.PaginarAsync(query, buscar, "DevolucionId", pagina, 15);

            ViewBag.Buscar = buscar;
            ViewBag.Pagina = paginaActual;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalRegistros = totalRegistros;
            return View(items);
        }

        // GET: Devoluciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var devolucion = await _context.Devolucion.AsNoTracking()
                .Include(x => x.Cliente)
                .Include(x => x.Empleado)
                .Include(x => x.EstadoDevolucion)
                .Include(x => x.MotivoDevolucion)
                .Include(x => x.Pedido)
                .Include(x => x.Sucursal)
                .Include(x => x.TipoDevolucion)
                .Include(x => x.Venta)
                .FirstOrDefaultAsync(m => m.DevolucionId == id);
            if (devolucion == null)
            {
                return NotFound();
            }

            return View(devolucion);
        }

        // GET: Devoluciones/Create
        public async Task<IActionResult> Create()
        {
            await CargarListasDesplegablesAsync();
            return View();
        }

        // POST: Devoluciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DevolucionId,NumeroDevolucion,VentaId,PedidoId,ClienteId,SucursalId,EmpleadoId,TipoDevolucionId,MotivoDevolucionId,EstadoDevolucionId,FechaSolicitud,FechaResolucion,Observaciones")] Devolucion devolucion)
        {
            ModelState.Remove("Cliente");
            ModelState.Remove("Empleado");
            ModelState.Remove("EstadoDevolucion");
            ModelState.Remove("MotivoDevolucion");
            ModelState.Remove("Pedido");
            ModelState.Remove("Sucursal");
            ModelState.Remove("TipoDevolucion");
            ModelState.Remove("Venta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(devolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, "No se pudo guardar el registro: " + (ex.InnerException?.Message ?? ex.Message));
                }
            }

            await CargarListasDesplegablesAsync(devolucion);
            return View(devolucion);
        }

        // GET: Devoluciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var devolucion = await _context.Devolucion.FindAsync(id);
            if (devolucion == null)
            {
                return NotFound();
            }

            await CargarListasDesplegablesAsync(devolucion);
            return View(devolucion);
        }

        // POST: Devoluciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DevolucionId,NumeroDevolucion,VentaId,PedidoId,ClienteId,SucursalId,EmpleadoId,TipoDevolucionId,MotivoDevolucionId,EstadoDevolucionId,FechaSolicitud,FechaResolucion,Observaciones")] Devolucion devolucion)
        {
            if (id != devolucion.DevolucionId)
            {
                return NotFound();
            }

            ModelState.Remove("Cliente");
            ModelState.Remove("Empleado");
            ModelState.Remove("EstadoDevolucion");
            ModelState.Remove("MotivoDevolucion");
            ModelState.Remove("Pedido");
            ModelState.Remove("Sucursal");
            ModelState.Remove("TipoDevolucion");
            ModelState.Remove("Venta");
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(devolucion);
                    await _context.SaveChangesAsync();
                    TempData["MensajeExito"] = "Registro actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DevolucionExists(devolucion.DevolucionId))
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

            await CargarListasDesplegablesAsync(devolucion);
            return View(devolucion);
        }

        // GET: Devoluciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var devolucion = await _context.Devolucion.AsNoTracking()
                .Include(x => x.Cliente)
                .Include(x => x.Empleado)
                .Include(x => x.EstadoDevolucion)
                .Include(x => x.MotivoDevolucion)
                .Include(x => x.Pedido)
                .Include(x => x.Sucursal)
                .Include(x => x.TipoDevolucion)
                .Include(x => x.Venta)
                .FirstOrDefaultAsync(m => m.DevolucionId == id);
            if (devolucion == null)
            {
                return NotFound();
            }

            return View(devolucion);
        }

        // POST: Devoluciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var devolucion = await _context.Devolucion.FindAsync(id);
            if (devolucion != null)
            {
                try
                {
                    _context.Devolucion.Remove(devolucion);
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

        private bool DevolucionExists(int id)
        {
            return _context.Devolucion.Any(e => e.DevolucionId == id);
        }

        private async Task CargarListasDesplegablesAsync(Devolucion? modelo = null)
        {
            ViewData["ClienteId"] = await _lookup.CrearSelectListAsync("Cliente", modelo?.ClienteId);
            ViewData["EmpleadoId"] = await _lookup.CrearSelectListAsync("Empleado", modelo?.EmpleadoId);
            ViewData["EstadoDevolucionId"] = await _lookup.CrearSelectListAsync("EstadoDevolucion", modelo?.EstadoDevolucionId);
            ViewData["MotivoDevolucionId"] = await _lookup.CrearSelectListAsync("MotivoDevolucion", modelo?.MotivoDevolucionId);
            ViewData["PedidoId"] = await _lookup.CrearSelectListAsync("Pedido", modelo?.PedidoId);
            ViewData["SucursalId"] = await _lookup.CrearSelectListAsync("Sucursal", modelo?.SucursalId);
            ViewData["TipoDevolucionId"] = await _lookup.CrearSelectListAsync("TipoDevolucion", modelo?.TipoDevolucionId);
            ViewData["VentaId"] = await _lookup.CrearSelectListAsync("Venta", modelo?.VentaId);
        }
    }
}
