using System.Security.Claims;
using BodegaPagina.Data;
using BodegaPagina.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BodegaPagina.Controllers;

/// <summary>
/// Administra altas y bajas de las 7 tablas con llave primaria compuesta
/// desde la pantalla de su entidad principal.
/// </summary>
[Authorize(Roles = "ADMIN")]
public class RelacionesCompuestasController : Controller
{
    private readonly BodegaAurreraContext _context;

    public RelacionesCompuestasController(BodegaAurreraContext context)
    {
        _context = context;
    }

    private int? UsuarioActualId =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    private IActionResult Redirigir(string? returnUrl, string fallbackController, int id)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction("Edit", fallbackController, new { id });
    }

    // 1. EmpleadoSucursal
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarEmpleadoSucursal(
        int empleadoId, int sucursalId, DateOnly fechaInicio, DateOnly? fechaFin, bool esPrincipal, string? motivoAsignacion, string? returnUrl)
    {
        try
        {
            _context.EmpleadoSucursal.Add(new EmpleadoSucursal
            {
                EmpleadoId = empleadoId,
                SucursalId = sucursalId,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                EsPrincipal = esPrincipal,
                MotivoAsignacion = motivoAsignacion
            });
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = "Sucursal asignada al empleado.";
        }
        catch (DbUpdateException ex)
        {
            TempData["MensajeError"] = "No se pudo asignar la sucursal: " + (ex.InnerException?.Message ?? ex.Message);
        }
        return Redirigir(returnUrl, "Empleados", empleadoId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarEmpleadoSucursal(int empleadoId, int sucursalId, DateOnly fechaInicio, string? returnUrl)
    {
        var item = await _context.EmpleadoSucursal.FindAsync(empleadoId, sucursalId, fechaInicio);
        if (item != null)
        {
            _context.EmpleadoSucursal.Remove(item);
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = "Asignación de sucursal eliminada.";
        }
        return Redirigir(returnUrl, "Empleados", empleadoId);
    }

    // 2. EmpleadoDepartamento (deriva DepartamentoId desde Puesto para respetar FK compuesta Puesto_Departamento)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarEmpleadoDepartamento(
        int empleadoId, int puestoId, DateOnly fechaInicio, DateOnly? fechaFin, string tipoAsignacion, string? returnUrl)
    {
        var puesto = await _context.Puesto.AsNoTracking().FirstOrDefaultAsync(p => p.PuestoId == puestoId);
        if (puesto == null)
        {
            TempData["MensajeError"] = "El puesto seleccionado no existe.";
            return Redirigir(returnUrl, "Empleados", empleadoId);
        }

        try
        {
            _context.EmpleadoDepartamento.Add(new EmpleadoDepartamento
            {
                EmpleadoId = empleadoId,
                DepartamentoId = puesto.DepartamentoId,
                PuestoId = puestoId,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                TipoAsignacion = string.IsNullOrWhiteSpace(tipoAsignacion) ? "Principal" : tipoAsignacion
            });
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = "Departamento y puesto asignados al empleado.";
        }
        catch (DbUpdateException ex)
        {
            TempData["MensajeError"] = "No se pudo asignar el departamento/puesto: " + (ex.InnerException?.Message ?? ex.Message);
        }
        return Redirigir(returnUrl, "Empleados", empleadoId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarEmpleadoDepartamento(int empleadoId, int departamentoId, DateOnly fechaInicio, string? returnUrl)
    {
        var item = await _context.EmpleadoDepartamento.FindAsync(empleadoId, departamentoId, fechaInicio);
        if (item != null)
        {
            _context.EmpleadoDepartamento.Remove(item);
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = "Asignación de departamento eliminada.";
        }
        return Redirigir(returnUrl, "Empleados", empleadoId);
    }

    // 3. ProductoCategoria
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarProductoCategoria(int productoId, int categoriaProductoId, string? returnUrl)
    {
        try
        {
            _context.ProductoCategoria.Add(new ProductoCategoria
            {
                ProductoId = productoId,
                CategoriaProductoId = categoriaProductoId,
                FechaAsignacion = DateTime.Now
            });
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = "Categoría agregada al producto.";
        }
        catch (DbUpdateException ex)
        {
            TempData["MensajeError"] = "No se pudo agregar la categoría: " + (ex.InnerException?.Message ?? ex.Message);
        }
        return Redirigir(returnUrl, "Productos", productoId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarProductoCategoria(int productoId, int categoriaProductoId, string? returnUrl)
    {
        var item = await _context.ProductoCategoria.FindAsync(productoId, categoriaProductoId);
        if (item != null)
        {
            _context.ProductoCategoria.Remove(item);
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = "Categoría desvinculada del producto.";
        }
        return Redirigir(returnUrl, "Productos", productoId);
    }

    // 4. ProductoImpuesto
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarProductoImpuesto(
        int productoId, int impuestoId, DateOnly fechaInicioVigencia, DateOnly? fechaFinVigencia, bool esIncluidoEnPrecio, string? returnUrl)
    {
        try
        {
            _context.ProductoImpuesto.Add(new ProductoImpuesto
            {
                ProductoId = productoId,
                ImpuestoId = impuestoId,
                FechaInicioVigencia = fechaInicioVigencia,
                FechaFinVigencia = fechaFinVigencia,
                EsIncluidoEnPrecio = esIncluidoEnPrecio
            });
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = "Impuesto asignado al producto.";
        }
        catch (DbUpdateException ex)
        {
            TempData["MensajeError"] = "No se pudo asignar el impuesto: " + (ex.InnerException?.Message ?? ex.Message);
        }
        return Redirigir(returnUrl, "Productos", productoId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarProductoImpuesto(int productoId, int impuestoId, DateOnly fechaInicioVigencia, string? returnUrl)
    {
        var item = await _context.ProductoImpuesto.FindAsync(productoId, impuestoId, fechaInicioVigencia);
        if (item != null)
        {
            _context.ProductoImpuesto.Remove(item);
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = "Impuesto desvinculado del producto.";
        }
        return Redirigir(returnUrl, "Productos", productoId);
    }

    // 5. ProductoPromocion
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarProductoPromocion(int promocionId, int productoId, decimal? descuentoEspecifico, string? returnUrl)
    {
        try
        {
            _context.ProductoPromocion.Add(new ProductoPromocion
            {
                PromocionId = promocionId,
                ProductoId = productoId,
                DescuentoEspecifico = descuentoEspecifico,
                FechaAlta = DateTime.Now
            });
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = "Producto agregado a la promoción.";
        }
        catch (DbUpdateException ex)
        {
            TempData["MensajeError"] = "No se pudo agregar el producto a la promoción: " + (ex.InnerException?.Message ?? ex.Message);
        }
        return Redirigir(returnUrl, "Promociones", promocionId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarProductoPromocion(int promocionId, int productoId, string? returnUrl)
    {
        var item = await _context.ProductoPromocion.FindAsync(promocionId, productoId);
        if (item != null)
        {
            _context.ProductoPromocion.Remove(item);
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = "Producto retirado de la promoción.";
        }
        return Redirigir(returnUrl, "Promociones", promocionId);
    }

    // 6. UsuarioRol
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarUsuarioRol(int usuarioSistemaId, int rolSistemaId, DateTime? fechaFin, bool activo, string? returnUrl)
    {
        try
        {
            var ahora = DateTime.UtcNow;
            // Evitar truncado o colisión de milisegundos con DATETIME2(0)
            var fechaSinMs = new DateTime(ahora.Year, ahora.Month, ahora.Day, ahora.Hour, ahora.Minute, ahora.Second, DateTimeKind.Utc);

            _context.UsuarioRol.Add(new UsuarioRol
            {
                UsuarioSistemaId = usuarioSistemaId,
                RolSistemaId = rolSistemaId,
                FechaAsignacion = fechaSinMs,
                AsignadoPorUsuarioSistemaId = UsuarioActualId,
                FechaFin = fechaFin,
                Activo = activo
            });
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = "Rol asignado al usuario.";
        }
        catch (DbUpdateException ex)
        {
            TempData["MensajeError"] = "No se pudo asignar el rol: " + (ex.InnerException?.Message ?? ex.Message);
        }
        return Redirigir(returnUrl, "UsuariosSistema", usuarioSistemaId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarUsuarioRol(int usuarioSistemaId, int rolSistemaId, DateTime fechaAsignacion, string? returnUrl)
    {
        var item = await _context.UsuarioRol.FirstOrDefaultAsync(ur =>
            ur.UsuarioSistemaId == usuarioSistemaId &&
            ur.RolSistemaId == rolSistemaId &&
            ur.FechaAsignacion == fechaAsignacion);
        if (item != null)
        {
            _context.UsuarioRol.Remove(item);
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = "Asignación de rol eliminada.";
        }
        return Redirigir(returnUrl, "UsuariosSistema", usuarioSistemaId);
    }

    // 7. RolPermiso
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AgregarRolPermiso(int rolSistemaId, int permisoSistemaId, string? returnUrl)
    {
        try
        {
            _context.RolPermiso.Add(new RolPermiso
            {
                RolSistemaId = rolSistemaId,
                PermisoSistemaId = permisoSistemaId,
                FechaAsignacion = DateTime.UtcNow,
                AsignadoPorUsuarioSistemaId = UsuarioActualId
            });
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = "Permiso agregado al rol.";
        }
        catch (DbUpdateException ex)
        {
            TempData["MensajeError"] = "No se pudo asignar el permiso: " + (ex.InnerException?.Message ?? ex.Message);
        }
        return Redirigir(returnUrl, "RolesSistema", rolSistemaId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarRolPermiso(int rolSistemaId, int permisoSistemaId, string? returnUrl)
    {
        var item = await _context.RolPermiso.FindAsync(rolSistemaId, permisoSistemaId);
        if (item != null)
        {
            _context.RolPermiso.Remove(item);
            await _context.SaveChangesAsync();
            TempData["MensajeExito"] = "Permiso retirado del rol.";
        }
        return Redirigir(returnUrl, "RolesSistema", rolSistemaId);
    }
}
