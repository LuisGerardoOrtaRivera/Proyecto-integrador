using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BodegaPagina.ViewModels;

public sealed class AdministracionUsuariosIndexViewModel
{
    public string? Buscar { get; set; }
    public bool? Activo { get; set; }
    public int Pagina { get; set; } = 1;
    public int TotalPaginas { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public int? UsuarioActualId { get; set; }
    public IReadOnlyList<UsuarioAdministracionFilaViewModel> Usuarios { get; set; } = Array.Empty<UsuarioAdministracionFilaViewModel>();
}

public sealed class UsuarioAdministracionFilaViewModel
{
    public int UsuarioSistemaId { get; set; }
    public int EmpleadoId { get; set; }
    public string NumeroEmpleado { get; set; } = string.Empty;
    public string NombreEmpleado { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? UltimoAcceso { get; set; }
    public string RolesTexto { get; set; } = string.Empty;
}

public sealed class CrearUsuarioAdminViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un EmpleadoID existente.")]
    public int EmpleadoId { get; set; }

    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre de usuario no puede exceder 100 caracteres.")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Escribe un correo válido.")]
    [StringLength(254, ErrorMessage = "El correo no puede exceder 254 caracteres.")]
    public string Correo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña inicial es obligatoria.")]
    [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    [MaxLength(128, ErrorMessage = "La contraseña no puede exceder 128 caracteres.")]
    public string ContrasenaInicial { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirma la contraseña.")]
    [Compare(nameof(ContrasenaInicial), ErrorMessage = "Las contraseñas no coinciden.")]
    public string ConfirmarContrasena { get; set; } = string.Empty;

    public List<int> RolesSeleccionados { get; set; } = new();
    public List<SelectListItem> Empleados { get; set; } = new();
    public List<RolOpcionAdminViewModel> Roles { get; set; } = new();
}

public sealed class RolOpcionAdminViewModel
{
    public int RolSistemaId { get; set; }
    public string CodigoRol { get; set; } = string.Empty;
    public string NombreRol { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool EsRolSistema { get; set; }
    public bool Activo { get; set; }
    public bool Seleccionado { get; set; }
}

public sealed class AsignarRolesAdminViewModel
{
    public int UsuarioSistemaId { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public bool UsuarioActivo { get; set; }
    public List<int> RolesSeleccionados { get; set; } = new();
    public List<RolOpcionAdminViewModel> Roles { get; set; } = new();
}

public sealed class RestablecerContrasenaAdminViewModel
{
    public int UsuarioSistemaId { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escribe la nueva contraseña.")]
    [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    [MaxLength(128, ErrorMessage = "La contraseña no puede exceder 128 caracteres.")]
    public string NuevaContrasena { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirma la nueva contraseña.")]
    [Compare(nameof(NuevaContrasena), ErrorMessage = "Las contraseñas no coinciden.")]
    public string ConfirmarContrasena { get; set; } = string.Empty;
}

public sealed class AdministracionRolesIndexViewModel
{
    public IReadOnlyList<RolAdminResumenViewModel> Roles { get; set; } = Array.Empty<RolAdminResumenViewModel>();
}

public sealed class RolAdminResumenViewModel
{
    public int RolSistemaId { get; set; }
    public string CodigoRol { get; set; } = string.Empty;
    public string NombreRol { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool EsRolSistema { get; set; }
    public bool Activo { get; set; }
    public IReadOnlyList<PermisoAdminResumenViewModel> Permisos { get; set; } = Array.Empty<PermisoAdminResumenViewModel>();
}

public sealed class PermisoAdminResumenViewModel
{
    public string CodigoPermiso { get; set; } = string.Empty;
    public string NombrePermiso { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
    public string Recurso { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public sealed class BitacoraAdminIndexViewModel
{
    public DateTime? Desde { get; set; }
    public DateTime? Hasta { get; set; }
    public int? UsuarioSistemaId { get; set; }
    public int Pagina { get; set; } = 1;
    public int TotalPaginas { get; set; } = 1;
    public int TotalRegistros { get; set; }
    public string? ErrorFiltro { get; set; }
    public List<SelectListItem> Usuarios { get; set; } = new();
    public IReadOnlyList<BitacoraAdminFilaViewModel> Eventos { get; set; } = Array.Empty<BitacoraAdminFilaViewModel>();
}

public sealed class BitacoraAdminFilaViewModel
{
    public int BitacoraAuditoriaId { get; set; }
    public DateTime FechaEvento { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public string TipoEvento { get; set; } = string.Empty;
    public string? TablaAfectada { get; set; }
    public int? RegistroId { get; set; }
    public string Resultado { get; set; } = string.Empty;
    public string? DireccionIp { get; set; }
}
