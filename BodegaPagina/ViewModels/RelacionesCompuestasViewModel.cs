using BodegaPagina.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BodegaPagina.ViewModels;

public class RelacionesCompuestasViewModel
{
    public string Entidad { get; set; } = string.Empty;
    public int EntidadId { get; set; }
    public string ReturnUrl { get; set; } = string.Empty;

    // Empleado -> EmpleadoSucursal, EmpleadoDepartamento
    public List<EmpleadoSucursal> EmpleadoSucursales { get; set; } = [];
    public List<EmpleadoDepartamento> EmpleadoDepartamentos { get; set; } = [];
    public SelectList? SucursalesSelect { get; set; }
    public SelectList? PuestosSelect { get; set; }

    // Producto -> ProductoCategoria, ProductoImpuesto
    public List<ProductoCategoria> ProductoCategorias { get; set; } = [];
    public List<ProductoImpuesto> ProductoImpuestos { get; set; } = [];
    public SelectList? CategoriasSelect { get; set; }
    public SelectList? ImpuestosSelect { get; set; }

    // Promocion -> ProductoPromocion
    public List<ProductoPromocion> ProductoPromociones { get; set; } = [];
    public SelectList? ProductosSelect { get; set; }

    // UsuarioSistema -> UsuarioRol
    public List<UsuarioRol> UsuarioRoles { get; set; } = [];
    public SelectList? RolesSelect { get; set; }

    // RolSistema -> RolPermiso
    public List<RolPermiso> RolPermisos { get; set; } = [];
    public SelectList? PermisosSelect { get; set; }
}
