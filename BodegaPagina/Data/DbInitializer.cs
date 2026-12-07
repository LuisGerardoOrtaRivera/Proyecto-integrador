using System.Text;
using BodegaPagina.Models;
using BodegaPagina.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BodegaPagina.Data;

/// <summary>
/// Comandos CLI idempotentes para sembrar roles/usuarios iniciales y restablecer contraseñas
/// sin almacenar ninguna credencial en el código ni en el repositorio.
/// </summary>
public static class DbInitializer
{
    public static async Task<int> EjecutarComandoAsync(IServiceProvider services, string[] args)
    {
        if (args.Length == 0)
        {
            return 0;
        }

        var comando = args[0].Trim().ToLowerInvariant();
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BodegaAurreraContext>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<UsuarioSistema>>();
        var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();

        switch (comando)
        {
            case "seed-users":
                await SembrarRolesYUsuariosAsync(context, config, hasher);
                return 0;

            case "reset-password":
                var nombreUsuario = args.Length > 1 ? args[1] : SolicitarTexto("Nombre de usuario a restablecer (ej. demo.supervisor): ");
                if (string.IsNullOrWhiteSpace(nombreUsuario))
                {
                    Console.Error.WriteLine("Debe especificar un nombre de usuario.");
                    return 1;
                }

                var nueva = config["SeedUsers:ResetPassword"];
                if (string.IsNullOrWhiteSpace(nueva))
                {
                    nueva = SolicitarContrasena($"Nueva contraseña para '{nombreUsuario}': ");
                }

                var (exito, mensaje) = await authService.RestablecerContrasenaAsync(nombreUsuario, nueva ?? string.Empty);
                Console.WriteLine(mensaje);
                return exito ? 0 : 1;

            default:
                Console.Error.WriteLine($"Comando desconocido: {args[0]}. Use 'seed-users' o 'reset-password <usuario>'.");
                return 1;
        }
    }

    private static async Task SembrarRolesYUsuariosAsync(
        BodegaAurreraContext context,
        IConfiguration config,
        IPasswordHasher<UsuarioSistema> hasher)
    {
        var ahora = DateTime.UtcNow;

        // 1. Roles idempotentes: ADMIN (EsRolSistema=1) y CAJERO
        var rolAdmin = await AsegurarRolAsync(
            context,
            codigo: "ADMIN",
            nombre: "Administrador del sistema",
            descripcion: "Acceso completo al CRUD administrativo, configuración, seguridad y operación.",
            esRolSistema: true,
            ahora: ahora);

        var rolCajero = await AsegurarRolAsync(
            context,
            codigo: "CAJERO",
            nombre: "Cajero de punto de venta",
            descripcion: "Operación de turnos de caja, punto de venta y consultas operativas.",
            esRolSistema: false,
            ahora: ahora);

        // 2. Usuario admin ligado a DEMO-EMP-001
        var empAdmin = await context.Empleado
            .OrderBy(e => e.EmpleadoId)
            .FirstOrDefaultAsync(e => e.NumeroEmpleado == "DEMO-EMP-001")
            ?? await context.Empleado.OrderBy(e => e.EmpleadoId).FirstOrDefaultAsync();

        if (empAdmin is null)
        {
            throw new InvalidOperationException("No existe ningún empleado (DEMO-EMP-001) en la base de datos.");
        }

        await AsegurarUsuarioAsync(
            context,
            hasher,
            nombreUsuario: "admin",
            correo: "admin@bodegamax.local",
            empleadoId: empAdmin.EmpleadoId,
            rolId: rolAdmin.RolSistemaId,
            configKey: "SeedUsers:AdminPassword",
            config: config,
            ahora: ahora);

        // 3. Usuario cajero ligado a DEMO-EMP-002 (u otro empleado demo distinto de DEMO-EMP-001)
        var empCajero = await context.Empleado
            .OrderBy(e => e.EmpleadoId)
            .FirstOrDefaultAsync(e => e.NumeroEmpleado == "DEMO-EMP-002")
            ?? await context.Empleado.OrderBy(e => e.EmpleadoId).FirstOrDefaultAsync(e => e.EmpleadoId != empAdmin.EmpleadoId)
            ?? empAdmin;

        await AsegurarUsuarioAsync(
            context,
            hasher,
            nombreUsuario: "cajero",
            correo: "cajero@bodegamax.local",
            empleadoId: empCajero.EmpleadoId,
            rolId: rolCajero.RolSistemaId,
            configKey: "SeedUsers:CajeroPassword",
            config: config,
            ahora: ahora);

        Console.WriteLine("Siembra de roles (ADMIN, CAJERO) y usuarios (admin, cajero) completada.");
    }

    private static async Task<RolSistema> AsegurarRolAsync(
        BodegaAurreraContext context,
        string codigo,
        string nombre,
        string descripcion,
        bool esRolSistema,
        DateTime ahora)
    {
        var rol = await context.RolSistema.FirstOrDefaultAsync(r => r.CodigoRol == codigo);
        if (rol is null)
        {
            rol = new RolSistema
            {
                CodigoRol = codigo,
                NombreRol = nombre,
                Descripcion = descripcion,
                EsRolSistema = esRolSistema,
                Activo = true,
                FechaCreacion = ahora
            };
            context.RolSistema.Add(rol);
            await context.SaveChangesAsync();
            Console.WriteLine($"Rol '{codigo}' creado.");
        }
        else
        {
            Console.WriteLine($"Rol '{codigo}' ya existe (ID {rol.RolSistemaId}).");
        }

        return rol;
    }

    private static async Task AsegurarUsuarioAsync(
        BodegaAurreraContext context,
        IPasswordHasher<UsuarioSistema> hasher,
        string nombreUsuario,
        string correo,
        int empleadoId,
        int rolId,
        string configKey,
        IConfiguration config,
        DateTime ahora)
    {
        var usuario = await context.UsuarioSistema
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);

        if (usuario is null)
        {
            var password = config[configKey];
            if (string.IsNullOrWhiteSpace(password))
            {
                password = SolicitarContrasena($"Ingresa la contraseña inicial para '{nombreUsuario}' (mín. 6 caracteres): ");
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                throw new InvalidOperationException(
                    $"No se proporcionó una contraseña válida (>= 6 caracteres) para '{nombreUsuario}'. " +
                    $"Configura '{configKey}' con dotnet user-secrets o ingrésala de forma interactiva.");
            }

            usuario = new UsuarioSistema
            {
                EmpleadoId = empleadoId,
                NombreUsuario = nombreUsuario,
                Correo = correo,
                Activo = true,
                FechaCreacion = ahora
            };
            usuario.HashContrasena = hasher.HashPassword(usuario, password);

            context.UsuarioSistema.Add(usuario);
            await context.SaveChangesAsync();
            Console.WriteLine($"Usuario '{nombreUsuario}' creado (EmpleadoID {empleadoId}).");
        }
        else
        {
            // Si se pasó una contraseña explícita vía user-secrets, se mantiene intacta si ya tiene hash válido.
            Console.WriteLine($"Usuario '{nombreUsuario}' ya existe (ID {usuario.UsuarioSistemaId}).");
        }

        var tieneRol = await context.UsuarioRol.AnyAsync(ur =>
            ur.UsuarioSistemaId == usuario.UsuarioSistemaId &&
            ur.RolSistemaId == rolId &&
            ur.Activo &&
            ur.FechaFin == null);

        if (!tieneRol)
        {
            context.UsuarioRol.Add(new UsuarioRol
            {
                UsuarioSistemaId = usuario.UsuarioSistemaId,
                RolSistemaId = rolId,
                FechaAsignacion = ahora,
                AsignadoPorUsuarioSistemaId = null,
                FechaFin = null,
                Activo = true
            });
            await context.SaveChangesAsync();
            Console.WriteLine($"Rol asignado al usuario '{nombreUsuario}'.");
        }
    }

    private static string? SolicitarTexto(string prompt)
    {
        if (Console.IsInputRedirected)
        {
            return null;
        }
        Console.Write(prompt);
        return Console.ReadLine()?.Trim();
    }

    private static string? SolicitarContrasena(string prompt)
    {
        if (Console.IsInputRedirected)
        {
            return null;
        }

        Console.Write(prompt);
        var sb = new StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                break;
            }
            if (key.Key == ConsoleKey.Backspace)
            {
                if (sb.Length > 0)
                {
                    sb.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                sb.Append(key.KeyChar);
                Console.Write('*');
            }
        }
        return sb.ToString();
    }
}
