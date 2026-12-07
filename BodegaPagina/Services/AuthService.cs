using System.Security.Claims;
using BodegaPagina.Data;
using BodegaPagina.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BodegaPagina.Services;

public record AuthResult(bool Exito, string? MensajeError, ClaimsPrincipal? Principal, UsuarioSistema? Usuario);

public interface IAuthService
{
    Task<AuthResult> AutenticarAsync(string usuarioOCorreo, string contrasena, string? direccionIp, string? agenteUsuario);
    Task RegistrarCierreSesionAsync(int usuarioSistemaId, string? direccionIp, string? agenteUsuario);
    Task<(bool Exito, string Mensaje)> RestablecerContrasenaAsync(string nombreUsuario, string nuevaContrasena);
}

/// <summary>
/// Servicio de autenticación contra UsuarioSistema / UsuarioRol / RolSistema usando PasswordHasher.
/// </summary>
public class AuthService : IAuthService
{
    private readonly BodegaAurreraContext _context;
    private readonly IPasswordHasher<UsuarioSistema> _passwordHasher;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        BodegaAurreraContext context,
        IPasswordHasher<UsuarioSistema> passwordHasher,
        ILogger<AuthService> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<AuthResult> AutenticarAsync(
        string usuarioOCorreo,
        string contrasena,
        string? direccionIp,
        string? agenteUsuario)
    {
        var identificador = usuarioOCorreo.Trim();
        var usuario = await _context.UsuarioSistema
            .Include(u => u.Empleado)
            .Include(u => u.UsuarioRolUsuarioSistema)
                .ThenInclude(ur => ur.RolSistema)
                    .ThenInclude(r => r.RolPermiso)
                        .ThenInclude(rp => rp.PermisoSistema)
            .FirstOrDefaultAsync(u =>
                u.NombreUsuario == identificador || u.Correo == identificador);

        if (usuario is null)
        {
            await RegistrarAuditoriaAsync(null, "InicioSesion", "Fallo", direccionIp, agenteUsuario,
                $"Intento fallido para identificador '{identificador}'.");
            return new AuthResult(false, "Usuario o contraseña incorrectos.", null, null);
        }

        if (!usuario.Activo)
        {
            await RegistrarAuditoriaAsync(usuario.UsuarioSistemaId, "InicioSesion", "Denegado", direccionIp, agenteUsuario,
                "Usuario inactivo.");
            return new AuthResult(false, "La cuenta de usuario se encuentra desactivada.", null, null);
        }

        PasswordVerificationResult verificacion;
        try
        {
            verificacion = _passwordHasher.VerifyHashedPassword(usuario, usuario.HashContrasena, contrasena);
        }
        catch (FormatException)
        {
            // Los registros demo traen un marcador literal no válido como hash Base64.
            _logger.LogWarning("El usuario {NombreUsuario} tiene un hash de contraseña de marcador o con formato inválido.", usuario.NombreUsuario);
            await RegistrarAuditoriaAsync(usuario.UsuarioSistemaId, "InicioSesion", "Fallo", direccionIp, agenteUsuario,
                "Hash de contraseña no válido (marcador demo).");
            return new AuthResult(false, "Esta cuenta requiere restablecer su contraseña antes de iniciar sesión.", null, null);
        }

        if (verificacion == PasswordVerificationResult.Failed)
        {
            await RegistrarAuditoriaAsync(usuario.UsuarioSistemaId, "InicioSesion", "Fallo", direccionIp, agenteUsuario,
                "Contraseña incorrecta.");
            return new AuthResult(false, "Usuario o contraseña incorrectos.", null, null);
        }

        if (verificacion == PasswordVerificationResult.SuccessRehashNeeded)
        {
            usuario.HashContrasena = _passwordHasher.HashPassword(usuario, contrasena);
        }

        var ahora = DateTime.UtcNow;
        usuario.UltimoAcceso = ahora;
        await _context.SaveChangesAsync();

        var rolesActivos = usuario.UsuarioRolUsuarioSistema
            .Where(ur => ur.Activo && (ur.FechaFin == null || ur.FechaFin >= ahora) && ur.RolSistema.Activo)
            .Select(ur => ur.RolSistema)
            .DistinctBy(r => r.RolSistemaId)
            .ToList();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.UsuarioSistemaId.ToString()),
            new(ClaimTypes.Name, usuario.NombreUsuario),
            new(ClaimTypes.Email, usuario.Correo),
            new("EmpleadoId", usuario.EmpleadoId.ToString()),
            new("NombreCompleto", usuario.Empleado.NombreCompleto)
        };

        foreach (var rol in rolesActivos)
        {
            claims.Add(new Claim(ClaimTypes.Role, rol.CodigoRol));
            claims.Add(new Claim("RolNombre", rol.NombreRol));
        }

        var permisosActivos = rolesActivos
            .SelectMany(r => r.RolPermiso)
            .Where(rp => rp.PermisoSistema.Activo)
            .Select(rp => rp.PermisoSistema.CodigoPermiso)
            .Distinct(StringComparer.OrdinalIgnoreCase);

        foreach (var permiso in permisosActivos)
        {
            claims.Add(new Claim("permiso", permiso));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await RegistrarAuditoriaAsync(usuario.UsuarioSistemaId, "InicioSesion", "Exito", direccionIp, agenteUsuario,
            $"Roles: {string.Join(", ", rolesActivos.Select(r => r.CodigoRol))}");

        return new AuthResult(true, null, principal, usuario);
    }

    public async Task RegistrarCierreSesionAsync(int usuarioSistemaId, string? direccionIp, string? agenteUsuario)
    {
        await RegistrarAuditoriaAsync(usuarioSistemaId, "CierreSesion", "Exito", direccionIp, agenteUsuario, null);
    }

    public async Task<(bool Exito, string Mensaje)> RestablecerContrasenaAsync(string nombreUsuario, string nuevaContrasena)
    {
        if (string.IsNullOrWhiteSpace(nuevaContrasena) || nuevaContrasena.Length < 6)
        {
            return (false, "La contraseña debe tener al menos 6 caracteres.");
        }

        var usuario = await _context.UsuarioSistema
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario.Trim());

        if (usuario is null)
        {
            return (false, $"No se encontró el usuario '{nombreUsuario}'.");
        }

        usuario.HashContrasena = _passwordHasher.HashPassword(usuario, nuevaContrasena);
        await _context.SaveChangesAsync();

        await RegistrarAuditoriaAsync(usuario.UsuarioSistemaId, "Actualizar", "Exito", null, "CLI/Admin",
            "Restablecimiento de contraseña.");

        return (true, $"Contraseña actualizada correctamente para '{usuario.NombreUsuario}'.");
    }

    private async Task RegistrarAuditoriaAsync(
        int? usuarioSistemaId,
        string tipoEvento,
        string resultado,
        string? direccionIp,
        string? agenteUsuario,
        string? detalle)
    {
        try
        {
            var agente = agenteUsuario is { Length: > 512 } ? agenteUsuario[..512] : agenteUsuario;
            var ip = direccionIp is { Length: > 45 } ? direccionIp[..45] : direccionIp;

            _context.BitacoraAuditoria.Add(new BitacoraAuditoria
            {
                UsuarioSistemaId = usuarioSistemaId,
                FechaEvento = DateTime.UtcNow,
                TipoEvento = tipoEvento,
                TablaAfectada = nameof(UsuarioSistema),
                RegistroId = usuarioSistemaId,
                Resultado = resultado,
                DireccionIp = ip,
                AgenteUsuario = agente,
                DatosDespues = detalle
            });

            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo registrar el evento {TipoEvento} en BitacoraAuditoria.", tipoEvento);
        }
    }
}
