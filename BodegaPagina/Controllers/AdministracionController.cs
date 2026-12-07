using System.Security.Claims;
using BodegaPagina.Data;
using BodegaPagina.Models;
using BodegaPagina.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BodegaPagina.Controllers;

[Authorize(Roles = "ADMIN")]
public sealed class AdministracionController : Controller
{
    private const int TamanoPagina = 20;
    private readonly BodegaAurreraContext _context;
    private readonly IPasswordHasher<UsuarioSistema> _passwordHasher;
    private readonly ILogger<AdministracionController> _logger;

    public AdministracionController(
        BodegaAurreraContext context,
        IPasswordHasher<UsuarioSistema> passwordHasher,
        ILogger<AdministracionController> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? buscar, bool? activo, int pagina = 1)
    {
        var consulta = _context.UsuarioSistema.AsNoTracking();
        if (activo.HasValue)
            consulta = consulta.Where(u => u.Activo == activo.Value);

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var termino = buscar.Trim();
            consulta = consulta.Where(u =>
                u.NombreUsuario.Contains(termino) ||
                u.Correo.Contains(termino) ||
                u.Empleado.NumeroEmpleado.Contains(termino) ||
                u.Empleado.Nombres.Contains(termino) ||
                u.Empleado.ApellidoPaterno.Contains(termino) ||
                (u.Empleado.ApellidoMaterno != null && u.Empleado.ApellidoMaterno.Contains(termino)));
        }

        var total = await consulta.CountAsync();
        var paginas = Math.Max(1, (int)Math.Ceiling(total / (double)TamanoPagina));
        pagina = Math.Clamp(pagina, 1, paginas);
        var registros = await consulta
            .OrderBy(u => u.NombreUsuario)
            .Skip((pagina - 1) * TamanoPagina)
            .Take(TamanoPagina)
            .Select(u => new
            {
                u.UsuarioSistemaId,
                u.EmpleadoId,
                u.NombreUsuario,
                u.Correo,
                u.Activo,
                u.FechaCreacion,
                u.UltimoAcceso,
                u.Empleado.NumeroEmpleado,
                u.Empleado.Nombres,
                u.Empleado.ApellidoPaterno,
                u.Empleado.ApellidoMaterno
            })
            .ToListAsync();

        var ids = registros.Select(r => r.UsuarioSistemaId).ToArray();
        var ahora = DateTime.UtcNow;
        var asignaciones = await _context.UsuarioRol.AsNoTracking()
            .Where(ur => ids.Contains(ur.UsuarioSistemaId) && ur.Activo &&
                (ur.FechaFin == null || ur.FechaFin >= ahora) && ur.RolSistema.Activo)
            .OrderBy(ur => ur.RolSistema.CodigoRol)
            .Select(ur => new { ur.UsuarioSistemaId, ur.RolSistema.CodigoRol, ur.RolSistema.NombreRol })
            .ToListAsync();
        var rolesPorUsuario = asignaciones
            .GroupBy(a => a.UsuarioSistemaId)
            .ToDictionary(g => g.Key, g => string.Join(", ", g
                .Select(a => $"{a.CodigoRol} — {a.NombreRol}")
                .Distinct(StringComparer.OrdinalIgnoreCase)));

        var modelo = new AdministracionUsuariosIndexViewModel
        {
            Buscar = buscar?.Trim(),
            Activo = activo,
            Pagina = pagina,
            TotalPaginas = paginas,
            TotalRegistros = total,
            UsuarioActualId = ObtenerUsuarioActualId(),
            Usuarios = registros.Select(u => new UsuarioAdministracionFilaViewModel
            {
                UsuarioSistemaId = u.UsuarioSistemaId,
                EmpleadoId = u.EmpleadoId,
                NumeroEmpleado = u.NumeroEmpleado,
                NombreEmpleado = string.Join(" ", new[] { u.Nombres, u.ApellidoPaterno, u.ApellidoMaterno }
                    .Where(x => !string.IsNullOrWhiteSpace(x))),
                NombreUsuario = u.NombreUsuario,
                Correo = u.Correo,
                Activo = u.Activo,
                FechaCreacion = u.FechaCreacion,
                UltimoAcceso = u.UltimoAcceso,
                RolesTexto = rolesPorUsuario.GetValueOrDefault(u.UsuarioSistemaId, "Sin roles vigentes")
            }).ToArray()
        };

        return View(modelo);
    }

    [HttpGet]
    public async Task<IActionResult> CrearUsuario()
    {
        var modelo = new CrearUsuarioAdminViewModel();
        await CargarOpcionesCrearUsuarioAsync(modelo);
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CrearUsuario(CrearUsuarioAdminViewModel modelo)
    {
        var actorId = ObtenerUsuarioActualId();
        if (actorId is null)
            return Forbid();

        modelo.NombreUsuario = modelo.NombreUsuario?.Trim() ?? string.Empty;
        modelo.Correo = modelo.Correo?.Trim() ?? string.Empty;
        var rolesSolicitados = (modelo.RolesSeleccionados ?? new List<int>()).Distinct().ToArray();

        if (string.IsNullOrWhiteSpace(modelo.NombreUsuario))
            ModelState.AddModelError(nameof(modelo.NombreUsuario), "El nombre de usuario es obligatorio.");
        if (string.IsNullOrWhiteSpace(modelo.Correo))
            ModelState.AddModelError(nameof(modelo.Correo), "El correo es obligatorio.");
        if (rolesSolicitados.Length == 0)
            ModelState.AddModelError(nameof(modelo.RolesSeleccionados), "Selecciona al menos un rol activo.");
        if (modelo.EmpleadoId <= 0 || !await _context.Empleado.AsNoTracking().AnyAsync(e => e.EmpleadoId == modelo.EmpleadoId))
            ModelState.AddModelError(nameof(modelo.EmpleadoId), "El EmpleadoID seleccionado no existe.");

        if (!string.IsNullOrWhiteSpace(modelo.NombreUsuario) && await _context.UsuarioSistema.AsNoTracking()
                .AnyAsync(u => u.NombreUsuario == modelo.NombreUsuario))
            ModelState.AddModelError(nameof(modelo.NombreUsuario), "Ese nombre de usuario ya está registrado.");
        if (!string.IsNullOrWhiteSpace(modelo.Correo) && await _context.UsuarioSistema.AsNoTracking()
                .AnyAsync(u => u.Correo == modelo.Correo))
            ModelState.AddModelError(nameof(modelo.Correo), "Ese correo ya está registrado.");

        var roles = await _context.RolSistema.AsNoTracking()
            .Where(r => rolesSolicitados.Contains(r.RolSistemaId) && r.Activo)
            .OrderBy(r => r.CodigoRol)
            .ToListAsync();
        if (roles.Count != rolesSolicitados.Length)
            ModelState.AddModelError(nameof(modelo.RolesSeleccionados), "Uno o más roles ya no existen o están inactivos.");

        if (!ModelState.IsValid)
        {
            await CargarOpcionesCrearUsuarioAsync(modelo);
            return View(modelo);
        }

        var ahora = DateTime.UtcNow;
        var usuario = new UsuarioSistema
        {
            EmpleadoId = modelo.EmpleadoId,
            NombreUsuario = modelo.NombreUsuario,
            Correo = modelo.Correo,
            Activo = true,
            FechaCreacion = ahora
        };
        usuario.HashContrasena = _passwordHasher.HashPassword(usuario, modelo.ContrasenaInicial);

        await using var transaccion = await _context.Database.BeginTransactionAsync();
        try
        {
            _context.UsuarioSistema.Add(usuario);
            await _context.SaveChangesAsync();

            foreach (var rol in roles)
            {
                _context.UsuarioRol.Add(new UsuarioRol
                {
                    UsuarioSistemaId = usuario.UsuarioSistemaId,
                    RolSistemaId = rol.RolSistemaId,
                    FechaAsignacion = ahora,
                    AsignadoPorUsuarioSistemaId = actorId.Value,
                    FechaFin = null,
                    Activo = true
                });
            }

            _context.BitacoraAuditoria.Add(CrearEventoAuditoria(
                actorId.Value, "Crear", nameof(UsuarioSistema), usuario.UsuarioSistemaId,
                null, $"Cuenta creada; roles: {string.Join(", ", roles.Select(r => r.CodigoRol))}."));
            await _context.SaveChangesAsync();
            await transaccion.CommitAsync();
            TempData["AdministracionExito"] = "El usuario se creó correctamente.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateException ex)
        {
            await transaccion.RollbackAsync();
            _logger.LogWarning(ex, "No se pudo crear un usuario desde Administración.");
            ModelState.AddModelError(string.Empty, "No se pudo guardar el usuario. Verifica que el nombre y el correo sean únicos e inténtalo de nuevo.");
            await CargarOpcionesCrearUsuarioAsync(modelo);
            return View(modelo);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstadoUsuario(int id, bool activar, string? buscar, bool? activo, int pagina = 1)
    {
        var actorId = ObtenerUsuarioActualId();
        if (actorId is null)
            return Forbid();

        var usuario = await _context.UsuarioSistema.FirstOrDefaultAsync(u => u.UsuarioSistemaId == id);
        if (usuario is null)
            return NotFound();

        if (usuario.Activo == activar)
        {
            TempData["AdministracionAviso"] = "La cuenta ya tenía ese estado.";
        }
        else if (!activar && actorId.Value == usuario.UsuarioSistemaId)
        {
            TempData["AdministracionAviso"] = "No puedes desactivar tu propia sesión administrativa.";
        }
        else if (!activar && await EsUltimoAdministradorActivoAsync(usuario.UsuarioSistemaId))
        {
            TempData["AdministracionAviso"] = "No se puede desactivar al último administrador activo.";
        }
        else
        {
            var estadoAnterior = usuario.Activo ? "Activo" : "Inactivo";
            usuario.Activo = activar;
            _context.BitacoraAuditoria.Add(CrearEventoAuditoria(
                actorId.Value, "Actualizar", nameof(UsuarioSistema), usuario.UsuarioSistemaId,
                estadoAnterior, activar ? "Activo" : "Inactivo"));
            await _context.SaveChangesAsync();
            TempData["AdministracionExito"] = activar ? "La cuenta quedó activa." : "La cuenta quedó desactivada.";
        }

        return RedirectToAction(nameof(Index), new { buscar, activo, pagina });
    }

    [HttpGet]
    public async Task<IActionResult> AsignarRoles(int id)
    {
        var usuario = await _context.UsuarioSistema.AsNoTracking()
            .Where(u => u.UsuarioSistemaId == id)
            .Select(u => new { u.UsuarioSistemaId, u.NombreUsuario, u.Correo, u.Activo })
            .FirstOrDefaultAsync();
        if (usuario is null)
            return NotFound();

        var ahora = DateTime.UtcNow;
        var seleccionados = await _context.UsuarioRol.AsNoTracking()
            .Where(ur => ur.UsuarioSistemaId == id && ur.Activo &&
                (ur.FechaFin == null || ur.FechaFin >= ahora) && ur.RolSistema.Activo)
            .Select(ur => ur.RolSistemaId)
            .Distinct()
            .ToListAsync();
        var modelo = new AsignarRolesAdminViewModel
        {
            UsuarioSistemaId = usuario.UsuarioSistemaId,
            NombreUsuario = usuario.NombreUsuario,
            Correo = usuario.Correo,
            UsuarioActivo = usuario.Activo,
            RolesSeleccionados = seleccionados
        };
        await CargarRolesAsignacionAsync(modelo);
        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsignarRoles(AsignarRolesAdminViewModel modelo)
    {
        var actorId = ObtenerUsuarioActualId();
        if (actorId is null)
            return Forbid();

        var usuario = await _context.UsuarioSistema
            .Include(u => u.UsuarioRolUsuarioSistema)
                .ThenInclude(ur => ur.RolSistema)
            .FirstOrDefaultAsync(u => u.UsuarioSistemaId == modelo.UsuarioSistemaId);
        if (usuario is null)
            return NotFound();

        var seleccionados = (modelo.RolesSeleccionados ?? new List<int>()).Distinct().ToArray();
        var roles = await _context.RolSistema.AsNoTracking()
            .Where(r => seleccionados.Contains(r.RolSistemaId) && r.Activo)
            .OrderBy(r => r.CodigoRol)
            .ToListAsync();
        if (roles.Count != seleccionados.Length)
        {
            ModelState.AddModelError(nameof(modelo.RolesSeleccionados), "Uno o más roles no existen o están inactivos; actualiza la selección.");
            await RecargarAsignacionAsync(modelo, usuario);
            return View(modelo);
        }

        var ahora = DateTime.UtcNow;
        var asignacionesVigentes = usuario.UsuarioRolUsuarioSistema
            .Where(ur => ur.Activo && (ur.FechaFin == null || ur.FechaFin >= ahora) && ur.RolSistema.Activo)
            .ToList();
        var adminRoleId = await _context.RolSistema.AsNoTracking()
            .Where(r => r.CodigoRol == "ADMIN")
            .Select(r => (int?)r.RolSistemaId)
            .FirstOrDefaultAsync();
        var conservaAdmin = adminRoleId.HasValue && seleccionados.Contains(adminRoleId.Value);
        var teniaAdmin = adminRoleId.HasValue && asignacionesVigentes.Any(ur => ur.RolSistemaId == adminRoleId.Value);
        if (usuario.Activo && teniaAdmin && !conservaAdmin && await EsUltimoAdministradorActivoAsync(usuario.UsuarioSistemaId))
        {
            ModelState.AddModelError(nameof(modelo.RolesSeleccionados), "No se puede retirar el rol ADMIN al último administrador activo.");
            await RecargarAsignacionAsync(modelo, usuario);
            return View(modelo);
        }

        var codigosAnteriores = asignacionesVigentes.Select(ur => ur.RolSistema.CodigoRol)
            .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToArray();
        var idsSeleccionados = seleccionados.ToHashSet();
        foreach (var asignacion in asignacionesVigentes.Where(ur => !idsSeleccionados.Contains(ur.RolSistemaId)))
        {
            asignacion.Activo = false;
            asignacion.FechaFin = ahora < asignacion.FechaAsignacion ? asignacion.FechaAsignacion : ahora;
        }

        var idsVigentes = asignacionesVigentes.Select(ur => ur.RolSistemaId).ToHashSet();
        foreach (var rol in roles.Where(r => !idsVigentes.Contains(r.RolSistemaId)))
        {
            _context.UsuarioRol.Add(new UsuarioRol
            {
                UsuarioSistemaId = usuario.UsuarioSistemaId,
                RolSistemaId = rol.RolSistemaId,
                FechaAsignacion = ahora,
                AsignadoPorUsuarioSistemaId = actorId.Value,
                FechaFin = null,
                Activo = true
            });
        }

        var codigosNuevos = roles.Select(r => r.CodigoRol).OrderBy(x => x).ToArray();
        if (!codigosAnteriores.SequenceEqual(codigosNuevos, StringComparer.OrdinalIgnoreCase))
        {
            _context.BitacoraAuditoria.Add(CrearEventoAuditoria(
                actorId.Value, "Actualizar", nameof(UsuarioRol), usuario.UsuarioSistemaId,
                $"Roles: {string.Join(", ", codigosAnteriores)}",
                $"Roles: {string.Join(", ", codigosNuevos)}"));
            await _context.SaveChangesAsync();
            TempData["AdministracionExito"] = "Los roles se actualizaron conservando el historial de asignaciones.";
        }
        else
        {
            TempData["AdministracionAviso"] = "No hubo cambios en los roles vigentes.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> RestablecerContrasena(int id)
    {
        var usuario = await _context.UsuarioSistema.AsNoTracking()
            .Where(u => u.UsuarioSistemaId == id)
            .Select(u => new RestablecerContrasenaAdminViewModel
            {
                UsuarioSistemaId = u.UsuarioSistemaId,
                NombreUsuario = u.NombreUsuario
            })
            .FirstOrDefaultAsync();
        return usuario is null ? NotFound() : View(usuario);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RestablecerContrasena(RestablecerContrasenaAdminViewModel modelo)
    {
        var actorId = ObtenerUsuarioActualId();
        if (actorId is null)
            return Forbid();

        var usuario = await _context.UsuarioSistema.FirstOrDefaultAsync(u => u.UsuarioSistemaId == modelo.UsuarioSistemaId);
        if (usuario is null)
            return NotFound();

        modelo.NombreUsuario = usuario.NombreUsuario;
        if (!ModelState.IsValid)
            return View(modelo);

        usuario.HashContrasena = _passwordHasher.HashPassword(usuario, modelo.NuevaContrasena);
        _context.BitacoraAuditoria.Add(CrearEventoAuditoria(
            actorId.Value, "Actualizar", nameof(UsuarioSistema), usuario.UsuarioSistemaId,
            "Hash de contraseña existente (no expuesto)", "Contraseña restablecida; valor no registrado."));
        await _context.SaveChangesAsync();
        TempData["AdministracionExito"] = "La contraseña se restableció correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Roles()
    {
        var roles = await _context.RolSistema.AsNoTracking()
            .OrderBy(r => r.CodigoRol)
            .Select(r => new RolAdminResumenViewModel
            {
                RolSistemaId = r.RolSistemaId,
                CodigoRol = r.CodigoRol,
                NombreRol = r.NombreRol,
                Descripcion = r.Descripcion,
                EsRolSistema = r.EsRolSistema,
                Activo = r.Activo
            })
            .ToListAsync();
        var ids = roles.Select(r => r.RolSistemaId).ToArray();
        var permisos = await _context.RolPermiso.AsNoTracking()
            .Where(rp => ids.Contains(rp.RolSistemaId))
            .OrderBy(rp => rp.PermisoSistema.Modulo)
            .ThenBy(rp => rp.PermisoSistema.CodigoPermiso)
            .Select(rp => new
            {
                rp.RolSistemaId,
                rp.PermisoSistema.CodigoPermiso,
                rp.PermisoSistema.NombrePermiso,
                rp.PermisoSistema.Modulo,
                rp.PermisoSistema.Recurso,
                rp.PermisoSistema.Accion,
                rp.PermisoSistema.Activo
            })
            .ToListAsync();
        var permisosPorRol = permisos.GroupBy(p => p.RolSistemaId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<PermisoAdminResumenViewModel>)g.Select(p => new PermisoAdminResumenViewModel
            {
                CodigoPermiso = p.CodigoPermiso,
                NombrePermiso = p.NombrePermiso,
                Modulo = p.Modulo,
                Recurso = p.Recurso,
                Accion = p.Accion,
                Activo = p.Activo
            }).ToArray());

        foreach (var rol in roles)
            rol.Permisos = permisosPorRol.GetValueOrDefault(rol.RolSistemaId, Array.Empty<PermisoAdminResumenViewModel>());

        return View(new AdministracionRolesIndexViewModel { Roles = roles });
    }

    [HttpGet]
    public async Task<IActionResult> Bitacora(DateTime? desde, DateTime? hasta, int? usuarioSistemaId, int pagina = 1)
    {
        var modelo = new BitacoraAdminIndexViewModel
        {
            Desde = desde,
            Hasta = hasta,
            UsuarioSistemaId = usuarioSistemaId
        };

        var usuarios = await _context.UsuarioSistema.AsNoTracking()
            .OrderBy(u => u.NombreUsuario)
            .Select(u => new { u.UsuarioSistemaId, u.NombreUsuario })
            .ToListAsync();
        modelo.Usuarios = usuarios.Select(u => new SelectListItem
        {
            Value = u.UsuarioSistemaId.ToString(),
            Text = u.NombreUsuario,
            Selected = usuarioSistemaId == u.UsuarioSistemaId
        }).ToList();

        if (desde.HasValue && hasta.HasValue && desde.Value.Date > hasta.Value.Date)
        {
            modelo.ErrorFiltro = "La fecha inicial no puede ser posterior a la fecha final.";
            return View(modelo);
        }

        var consulta = _context.BitacoraAuditoria.AsNoTracking();
        if (usuarioSistemaId.HasValue)
            consulta = consulta.Where(b => b.UsuarioSistemaId == usuarioSistemaId.Value);
        if (desde.HasValue)
        {
            var inicio = desde.Value.Date;
            consulta = consulta.Where(b => b.FechaEvento >= inicio);
        }
        if (hasta.HasValue)
        {
            var finExclusivo = hasta.Value.Date.AddDays(1);
            consulta = consulta.Where(b => b.FechaEvento < finExclusivo);
        }

        modelo.TotalRegistros = await consulta.CountAsync();
        modelo.TotalPaginas = Math.Max(1, (int)Math.Ceiling(modelo.TotalRegistros / (double)TamanoPagina));
        modelo.Pagina = Math.Clamp(pagina, 1, modelo.TotalPaginas);
        var filas = await consulta
            .OrderByDescending(b => b.FechaEvento)
            .ThenByDescending(b => b.BitacoraAuditoriaId)
            .Skip((modelo.Pagina - 1) * TamanoPagina)
            .Take(TamanoPagina)
            .Select(b => new BitacoraAdminFilaViewModel
            {
                BitacoraAuditoriaId = b.BitacoraAuditoriaId,
                FechaEvento = b.FechaEvento,
                Usuario = b.UsuarioSistema != null ? b.UsuarioSistema.NombreUsuario : "Sistema",
                TipoEvento = b.TipoEvento,
                TablaAfectada = b.TablaAfectada,
                RegistroId = b.RegistroId,
                Resultado = b.Resultado,
                DireccionIp = b.DireccionIp
            })
            .ToListAsync();
        modelo.Eventos = filas;
        return View(modelo);
    }

    private async Task CargarOpcionesCrearUsuarioAsync(CrearUsuarioAdminViewModel modelo)
    {
        var empleados = await _context.Empleado.AsNoTracking()
            .OrderBy(e => e.NumeroEmpleado)
            .Select(e => new
            {
                e.EmpleadoId,
                e.NumeroEmpleado,
                e.Nombres,
                e.ApellidoPaterno,
                e.ApellidoMaterno,
                e.EstadoLaboral
            })
            .ToListAsync();
        modelo.Empleados = empleados.Select(e => new SelectListItem
        {
            Value = e.EmpleadoId.ToString(),
            Text = $"{e.NumeroEmpleado} — {string.Join(" ", new[] { e.Nombres, e.ApellidoPaterno, e.ApellidoMaterno }.Where(x => !string.IsNullOrWhiteSpace(x)))} ({e.EstadoLaboral})",
            Selected = modelo.EmpleadoId == e.EmpleadoId
        }).ToList();

        var roles = await _context.RolSistema.AsNoTracking()
            .Where(r => r.Activo)
            .OrderBy(r => r.CodigoRol)
            .Select(r => new RolOpcionAdminViewModel
            {
                RolSistemaId = r.RolSistemaId,
                CodigoRol = r.CodigoRol,
                NombreRol = r.NombreRol,
                Descripcion = r.Descripcion,
                EsRolSistema = r.EsRolSistema,
                Activo = r.Activo
            })
            .ToListAsync();
        var seleccionados = (modelo.RolesSeleccionados ?? new List<int>()).ToHashSet();
        foreach (var rol in roles)
            rol.Seleccionado = seleccionados.Contains(rol.RolSistemaId);
        modelo.Roles = roles;
    }

    private async Task CargarRolesAsignacionAsync(AsignarRolesAdminViewModel modelo)
    {
        var roles = await _context.RolSistema.AsNoTracking()
            .OrderByDescending(r => r.Activo)
            .ThenBy(r => r.CodigoRol)
            .Select(r => new RolOpcionAdminViewModel
            {
                RolSistemaId = r.RolSistemaId,
                CodigoRol = r.CodigoRol,
                NombreRol = r.NombreRol,
                Descripcion = r.Descripcion,
                EsRolSistema = r.EsRolSistema,
                Activo = r.Activo
            })
            .ToListAsync();
        var seleccionados = (modelo.RolesSeleccionados ?? new List<int>()).ToHashSet();
        foreach (var rol in roles)
            rol.Seleccionado = rol.Activo && seleccionados.Contains(rol.RolSistemaId);
        modelo.Roles = roles;
    }

    private async Task RecargarAsignacionAsync(AsignarRolesAdminViewModel modelo, UsuarioSistema usuario)
    {
        modelo.NombreUsuario = usuario.NombreUsuario;
        modelo.Correo = usuario.Correo;
        modelo.UsuarioActivo = usuario.Activo;
        await CargarRolesAsignacionAsync(modelo);
    }

    private async Task<bool> EsUltimoAdministradorActivoAsync(int usuarioId)
    {
        var ahora = DateTime.UtcNow;
        var tieneAdmin = await _context.UsuarioSistema.AsNoTracking()
            .Where(u => u.UsuarioSistemaId == usuarioId && u.Activo)
            .AnyAsync(u => u.UsuarioRolUsuarioSistema.Any(ur => ur.RolSistema.CodigoRol == "ADMIN" &&
                ur.RolSistema.Activo && ur.Activo && (ur.FechaFin == null || ur.FechaFin >= ahora)));
        if (!tieneAdmin)
            return false;

        var otrosAdministradores = await _context.UsuarioSistema.AsNoTracking()
            .Where(u => u.UsuarioSistemaId != usuarioId && u.Activo)
            .CountAsync(u => u.UsuarioRolUsuarioSistema.Any(ur => ur.RolSistema.CodigoRol == "ADMIN" &&
                ur.RolSistema.Activo && ur.Activo && (ur.FechaFin == null || ur.FechaFin >= ahora)));
        return otrosAdministradores == 0;
    }

    private int? ObtenerUsuarioActualId()
    {
        var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out var id) ? id : null;
    }

    private BitacoraAuditoria CrearEventoAuditoria(
        int actorId,
        string tipoEvento,
        string tabla,
        int registroId,
        string? antes,
        string? despues)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var agente = Request.Headers.UserAgent.ToString();
        return new BitacoraAuditoria
        {
            UsuarioSistemaId = actorId,
            FechaEvento = DateTime.UtcNow,
            TipoEvento = tipoEvento,
            TablaAfectada = tabla,
            RegistroId = registroId,
            Resultado = "Exito",
            DireccionIp = ip is { Length: > 45 } ? ip[..45] : ip,
            AgenteUsuario = agente.Length > 512 ? agente[..512] : agente,
            DatosAntes = antes,
            DatosDespues = despues
        };
    }
}
