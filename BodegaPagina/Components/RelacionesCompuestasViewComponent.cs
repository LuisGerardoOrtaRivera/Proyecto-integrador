using BodegaPagina.Data;
using BodegaPagina.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BodegaPagina.Components;

/// <summary>
/// Administra las 7 tablas con llave primaria compuesta dentro de la vista Edit/Details de su entidad principal.
/// </summary>
public class RelacionesCompuestasViewComponent : ViewComponent
{
    private readonly BodegaAurreraContext _context;

    public RelacionesCompuestasViewComponent(BodegaAurreraContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync(string entidad, int id)
    {
        var vm = new RelacionesCompuestasViewModel
        {
            Entidad = entidad,
            EntidadId = id,
            ReturnUrl = HttpContext.Request.Path + HttpContext.Request.QueryString
        };

        switch (entidad)
        {
            case "Empleado":
                vm.EmpleadoSucursales = await _context.EmpleadoSucursal.AsNoTracking()
                    .Include(x => x.Sucursal)
                    .Where(x => x.EmpleadoId == id)
                    .OrderByDescending(x => x.FechaInicio)
                    .ToListAsync();

                vm.EmpleadoDepartamentos = await _context.EmpleadoDepartamento.AsNoTracking()
                    .Include(x => x.Departamento)
                    .Include(x => x.Puesto)
                    .Where(x => x.EmpleadoId == id)
                    .OrderByDescending(x => x.FechaInicio)
                    .ToListAsync();

                var sucursales = await _context.Sucursal.AsNoTracking()
                    .OrderBy(s => s.CodigoSucursal)
                    .Select(s => new { s.SucursalId, Texto = $"{s.CodigoSucursal} - {s.Nombre}" })
                    .ToListAsync();
                vm.SucursalesSelect = new SelectList(sucursales, "SucursalId", "Texto");

                var puestos = await _context.Puesto.AsNoTracking()
                    .Include(p => p.Departamento)
                    .OrderBy(p => p.Departamento.Nombre).ThenBy(p => p.Nombre)
                    .Select(p => new { p.PuestoId, Texto = $"{p.Departamento.Nombre} — {p.CodigoPuesto} - {p.Nombre}" })
                    .ToListAsync();
                vm.PuestosSelect = new SelectList(puestos, "PuestoId", "Texto");
                break;

            case "Producto":
                vm.ProductoCategorias = await _context.ProductoCategoria.AsNoTracking()
                    .Include(x => x.CategoriaProducto)
                    .Where(x => x.ProductoId == id)
                    .OrderBy(x => x.CategoriaProducto.Nombre)
                    .ToListAsync();

                vm.ProductoImpuestos = await _context.ProductoImpuesto.AsNoTracking()
                    .Include(x => x.Impuesto)
                    .Where(x => x.ProductoId == id)
                    .OrderByDescending(x => x.FechaInicioVigencia)
                    .ToListAsync();

                var categorias = await _context.CategoriaProducto.AsNoTracking()
                    .OrderBy(c => c.Nombre)
                    .Select(c => new { c.CategoriaProductoId, Texto = $"{c.CodigoCategoria} - {c.Nombre}" })
                    .ToListAsync();
                vm.CategoriasSelect = new SelectList(categorias, "CategoriaProductoId", "Texto");

                var impuestos = await _context.Impuesto.AsNoTracking()
                    .OrderBy(i => i.Nombre)
                    .Select(i => new { i.ImpuestoId, Texto = $"{i.CodigoImpuesto} - {i.Nombre} ({i.TasaPorcentaje:0.##}%)" })
                    .ToListAsync();
                vm.ImpuestosSelect = new SelectList(impuestos, "ImpuestoId", "Texto");
                break;

            case "Promocion":
                vm.ProductoPromociones = await _context.ProductoPromocion.AsNoTracking()
                    .Include(x => x.Producto)
                    .Where(x => x.PromocionId == id)
                    .OrderBy(x => x.Producto.Nombre)
                    .ToListAsync();

                var productos = await _context.Producto.AsNoTracking()
                    .OrderBy(p => p.Nombre)
                    .Select(p => new { p.ProductoId, Texto = $"{p.Sku} - {p.Nombre}" })
                    .ToListAsync();
                vm.ProductosSelect = new SelectList(productos, "ProductoId", "Texto");
                break;

            case "UsuarioSistema":
                vm.UsuarioRoles = await _context.UsuarioRol.AsNoTracking()
                    .Include(x => x.RolSistema)
                    .Where(x => x.UsuarioSistemaId == id)
                    .OrderByDescending(x => x.FechaAsignacion)
                    .ToListAsync();

                var roles = await _context.RolSistema.AsNoTracking()
                    .OrderBy(r => r.NombreRol)
                    .Select(r => new { r.RolSistemaId, Texto = $"{r.CodigoRol} - {r.NombreRol}" })
                    .ToListAsync();
                vm.RolesSelect = new SelectList(roles, "RolSistemaId", "Texto");
                break;

            case "RolSistema":
                vm.RolPermisos = await _context.RolPermiso.AsNoTracking()
                    .Include(x => x.PermisoSistema)
                    .Where(x => x.RolSistemaId == id)
                    .OrderBy(x => x.PermisoSistema.CodigoPermiso)
                    .ToListAsync();

                var permisos = await _context.PermisoSistema.AsNoTracking()
                    .OrderBy(p => p.CodigoPermiso)
                    .Select(p => new { p.PermisoSistemaId, Texto = $"{p.CodigoPermiso} - {p.NombrePermiso}" })
                    .ToListAsync();
                vm.PermisosSelect = new SelectList(permisos, "PermisoSistemaId", "Texto");
                break;
        }

        return View(vm);
    }
}
