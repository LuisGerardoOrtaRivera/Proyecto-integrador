using System.Linq.Expressions;
using System.Reflection;
using BodegaPagina.Data;
using BodegaPagina.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BodegaPagina.Services;

/// <summary>
/// Provee listas desplegables (SelectList) legibles para llaves foráneas y formateo
/// de entidades relacionadas para las vistas CRUD de Bodegamax.
/// </summary>
public class CatalogoLookupService
{
    private readonly BodegaAurreraContext _context;

    public CatalogoLookupService(BodegaAurreraContext context)
    {
        _context = context;
    }

    public async Task<SelectList> CrearSelectListAsync(string entitySetName, object? selectedValue = null)
    {
        var items = entitySetName switch
        {
            nameof(Empresa) => await _context.Empresa.AsNoTracking()
                .OrderBy(e => e.RazonSocial)
                .Select(e => new SelectListItem { Value = e.EmpresaId.ToString(), Text = $"{e.RazonSocial} ({e.Rfc ?? e.EmpresaId.ToString()})" })
                .ToListAsync(),
            nameof(TipoSucursal) => await _context.TipoSucursal.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.TipoSucursalId.ToString(), Text = $"{e.CodigoTipo} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Sucursal) => await _context.Sucursal.AsNoTracking()
                .OrderBy(e => e.CodigoSucursal)
                .Select(e => new SelectListItem { Value = e.SucursalId.ToString(), Text = $"{e.CodigoSucursal} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Region) => await _context.Region.AsNoTracking()
                .OrderBy(e => e.CodigoRegion)
                .Select(e => new SelectListItem { Value = e.RegionId.ToString(), Text = $"{e.CodigoRegion} - {e.Nombre}" })
                .ToListAsync(),
            nameof(ZonaOperativa) => await _context.ZonaOperativa.AsNoTracking()
                .OrderBy(e => e.CodigoZona)
                .Select(e => new SelectListItem { Value = e.ZonaOperativaId.ToString(), Text = $"{e.CodigoZona} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Departamento) => await _context.Departamento.AsNoTracking()
                .OrderBy(e => e.CodigoDepartamento)
                .Select(e => new SelectListItem { Value = e.DepartamentoId.ToString(), Text = $"{e.CodigoDepartamento} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Puesto) => await _context.Puesto.AsNoTracking()
                .OrderBy(e => e.CodigoPuesto)
                .Select(e => new SelectListItem { Value = e.PuestoId.ToString(), Text = $"{e.CodigoPuesto} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Empleado) => await _context.Empleado.AsNoTracking()
                .OrderBy(e => e.NumeroEmpleado)
                .Select(e => new SelectListItem { Value = e.EmpleadoId.ToString(), Text = $"{e.NumeroEmpleado} - {e.Nombres} {e.ApellidoPaterno}" })
                .ToListAsync(),
            nameof(Pais) => await _context.Pais.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.PaisId.ToString(), Text = $"{e.CodigoIso2} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Estado) => await _context.Estado.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.EstadoId.ToString(), Text = $"{e.ClaveEstado} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Municipio) => await _context.Municipio.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.MunicipioId.ToString(), Text = e.Nombre })
                .ToListAsync(),
            nameof(CodigoPostal) => await _context.CodigoPostal.AsNoTracking()
                .OrderBy(e => e.Codigo)
                .Select(e => new SelectListItem { Value = e.CodigoPostalId.ToString(), Text = $"{e.Codigo} - {e.Localidad ?? "Sin localidad"}" })
                .ToListAsync(),
            nameof(Colonia) => await _context.Colonia.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.ColoniaId.ToString(), Text = e.Nombre })
                .ToListAsync(),
            nameof(TipoDireccion) => await _context.TipoDireccion.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.TipoDireccionId.ToString(), Text = $"{e.CodigoTipoDireccion} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Direccion) => await _context.Direccion.AsNoTracking()
                .OrderBy(e => e.Calle)
                .Select(e => new SelectListItem { Value = e.DireccionId.ToString(), Text = $"{e.Calle} {e.NumeroExterior}".Trim() })
                .ToListAsync(),
            nameof(TipoCliente) => await _context.TipoCliente.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.TipoClienteId.ToString(), Text = $"{e.Codigo} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Cliente) => await _context.Cliente.AsNoTracking()
                .OrderBy(e => e.CodigoCliente)
                .Select(e => new SelectListItem { Value = e.ClienteId.ToString(), Text = $"{e.CodigoCliente} - {e.Nombres} {e.ApellidoPaterno}" })
                .ToListAsync(),
            nameof(ProgramaLealtad) => await _context.ProgramaLealtad.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.ProgramaLealtadId.ToString(), Text = $"{e.Codigo} - {e.Nombre}" })
                .ToListAsync(),
            nameof(NivelLealtad) => await _context.NivelLealtad.AsNoTracking()
                .OrderBy(e => e.UmbralPuntos)
                .Select(e => new SelectListItem { Value = e.NivelLealtadId.ToString(), Text = $"{e.Codigo} - {e.Nombre}" })
                .ToListAsync(),
            nameof(ClienteProgramaLealtad) => await _context.ClienteProgramaLealtad.AsNoTracking()
                .Include(e => e.Cliente)
                .Include(e => e.ProgramaLealtad)
                .Select(e => new SelectListItem { Value = e.ClienteProgramaLealtadId.ToString(), Text = $"{e.Cliente.CodigoCliente} - {e.ProgramaLealtad.Nombre}" })
                .ToListAsync(),
            nameof(CategoriaProducto) => await _context.CategoriaProducto.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.CategoriaProductoId.ToString(), Text = $"{e.CodigoCategoria} - {e.Nombre}" })
                .ToListAsync(),
            nameof(SubcategoriaProducto) => await _context.SubcategoriaProducto.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.SubcategoriaProductoId.ToString(), Text = $"{e.CodigoSubcategoria} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Marca) => await _context.Marca.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.MarcaId.ToString(), Text = $"{e.CodigoMarca} - {e.Nombre}" })
                .ToListAsync(),
            nameof(UnidadMedida) => await _context.UnidadMedida.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.UnidadMedidaId.ToString(), Text = $"{e.Abreviatura} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Producto) => await _context.Producto.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.ProductoId.ToString(), Text = $"{e.Sku} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Impuesto) => await _context.Impuesto.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.ImpuestoId.ToString(), Text = $"{e.CodigoImpuesto} - {e.Nombre} ({e.TasaPorcentaje:0.##}%)" })
                .ToListAsync(),
            nameof(ListaPrecio) => await _context.ListaPrecio.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.ListaPrecioId.ToString(), Text = $"{e.CodigoLista} - {e.Nombre}" })
                .ToListAsync(),
            nameof(PrecioProducto) => await _context.PrecioProducto.AsNoTracking()
                .Include(e => e.Producto)
                .Include(e => e.ListaPrecio)
                .Select(e => new SelectListItem { Value = e.PrecioProductoId.ToString(), Text = $"{e.Producto.Sku} ({e.ListaPrecio.CodigoLista}) - ${e.Precio:N2}" })
                .ToListAsync(),
            nameof(Proveedor) => await _context.Proveedor.AsNoTracking()
                .OrderBy(e => e.RazonSocial)
                .Select(e => new SelectListItem { Value = e.ProveedorId.ToString(), Text = $"{e.NombreComercial ?? e.RazonSocial} ({e.Rfc})" })
                .ToListAsync(),
            nameof(ProductoProveedor) => await _context.ProductoProveedor.AsNoTracking()
                .Include(e => e.Producto)
                .Include(e => e.Proveedor)
                .Select(e => new SelectListItem { Value = e.ProductoProveedorId.ToString(), Text = $"{e.Producto.Sku} - {e.Proveedor.NombreComercial ?? e.Proveedor.RazonSocial}" })
                .ToListAsync(),
            nameof(OrdenCompra) => await _context.OrdenCompra.AsNoTracking()
                .OrderByDescending(e => e.FechaOrden)
                .Select(e => new SelectListItem { Value = e.OrdenCompraId.ToString(), Text = $"{e.NumeroOrden} ({e.Estado})" })
                .ToListAsync(),
            nameof(DetalleOrdenCompra) => await _context.DetalleOrdenCompra.AsNoTracking()
                .Include(e => e.OrdenCompra)
                .Include(e => e.Producto)
                .Select(e => new SelectListItem { Value = e.DetalleOrdenCompraId.ToString(), Text = $"{e.OrdenCompra.NumeroOrden} L{e.NumeroLinea} - {e.Producto.Sku}" })
                .ToListAsync(),
            nameof(RecepcionCompra) => await _context.RecepcionCompra.AsNoTracking()
                .OrderByDescending(e => e.FechaRecepcion)
                .Select(e => new SelectListItem { Value = e.RecepcionCompraId.ToString(), Text = $"{e.NumeroRecepcion} ({e.Estado})" })
                .ToListAsync(),
            nameof(DetalleRecepcion) => await _context.DetalleRecepcion.AsNoTracking()
                .Include(e => e.RecepcionCompra)
                .Include(e => e.DetalleOrdenCompra).ThenInclude(d => d.Producto)
                .Select(e => new SelectListItem { Value = e.DetalleRecepcionId.ToString(), Text = $"{e.RecepcionCompra.NumeroRecepcion} L{e.NumeroLinea} - {e.DetalleOrdenCompra.Producto.Sku}" })
                .ToListAsync(),
            nameof(TipoAlmacen) => await _context.TipoAlmacen.AsNoTracking()
                .OrderBy(e => e.NombreTipoAlmacen)
                .Select(e => new SelectListItem { Value = e.TipoAlmacenId.ToString(), Text = $"{e.CodigoTipoAlmacen} - {e.NombreTipoAlmacen}" })
                .ToListAsync(),
            nameof(Almacen) => await _context.Almacen.AsNoTracking()
                .OrderBy(e => e.CodigoAlmacen)
                .Select(e => new SelectListItem { Value = e.AlmacenId.ToString(), Text = $"{e.CodigoAlmacen} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Inventario) => await _context.Inventario.AsNoTracking()
                .Include(e => e.Almacen)
                .Include(e => e.Producto)
                .Select(e => new SelectListItem { Value = e.InventarioId.ToString(), Text = $"{e.Almacen.CodigoAlmacen} | {e.Producto.Sku} - {e.Producto.Nombre}" })
                .ToListAsync(),
            nameof(MovimientoInventario) => await _context.MovimientoInventario.AsNoTracking()
                .Include(e => e.Producto)
                .OrderByDescending(e => e.FechaMovimiento)
                .Select(e => new SelectListItem { Value = e.MovimientoInventarioId.ToString(), Text = $"#{e.MovimientoInventarioId} {e.TipoMovimiento} - {e.Producto.Sku} ({e.Cantidad:0.###})" })
                .ToListAsync(),
            nameof(ConteoInventario) => await _context.ConteoInventario.AsNoTracking()
                .Include(e => e.Inventario).ThenInclude(i => i.Producto)
                .Select(e => new SelectListItem { Value = e.ConteoInventarioId.ToString(), Text = $"Conteo #{e.NumeroConteo} - {e.Inventario.Producto.Sku}" })
                .ToListAsync(),
            nameof(SolicitudReabastecimiento) => await _context.SolicitudReabastecimiento.AsNoTracking()
                .OrderByDescending(e => e.FechaSolicitud)
                .Select(e => new SelectListItem { Value = e.SolicitudReabastecimientoId.ToString(), Text = $"{e.Folio} ({e.Estado})" })
                .ToListAsync(),
            nameof(DetalleSolicitudReabastecimiento) => await _context.DetalleSolicitudReabastecimiento.AsNoTracking()
                .Include(e => e.SolicitudReabastecimiento)
                .Include(e => e.Producto)
                .Select(e => new SelectListItem { Value = e.DetalleSolicitudReabastecimientoId.ToString(), Text = $"{e.SolicitudReabastecimiento.Folio} - {e.Producto.Sku}" })
                .ToListAsync(),
            nameof(Caja) => await _context.Caja.AsNoTracking()
                .Include(e => e.Sucursal)
                .Select(e => new SelectListItem { Value = e.CajaId.ToString(), Text = $"{e.NumeroCaja} ({e.Sucursal.CodigoSucursal})" })
                .ToListAsync(),
            nameof(TerminalPago) => await _context.TerminalPago.AsNoTracking()
                .Select(e => new SelectListItem { Value = e.TerminalPagoId.ToString(), Text = $"{e.NumeroTerminal} - {e.ProveedorTerminal ?? "Terminal"}" })
                .ToListAsync(),
            nameof(TurnoCaja) => await _context.TurnoCaja.AsNoTracking()
                .Include(e => e.Caja)
                .OrderByDescending(e => e.FechaHoraApertura)
                .Select(e => new SelectListItem { Value = e.TurnoCajaId.ToString(), Text = $"Turno #{e.TurnoCajaId} - {e.Caja.NumeroCaja} ({e.EstadoTurno})" })
                .ToListAsync(),
            nameof(MetodoPago) => await _context.MetodoPago.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.MetodoPagoId.ToString(), Text = $"{e.CodigoMetodo} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Venta) => await _context.Venta.AsNoTracking()
                .OrderByDescending(e => e.FechaHoraVenta)
                .Select(e => new SelectListItem { Value = e.VentaId.ToString(), Text = $"{e.Folio} (${e.Total:N2})" })
                .ToListAsync(),
            nameof(DetalleVenta) => await _context.DetalleVenta.AsNoTracking()
                .Include(e => e.Venta)
                .Include(e => e.Producto)
                .Select(e => new SelectListItem { Value = e.DetalleVentaId.ToString(), Text = $"{e.Venta.Folio} L{e.NumeroLinea} - {e.Producto.Sku}" })
                .ToListAsync(),
            nameof(PagoVenta) => await _context.PagoVenta.AsNoTracking()
                .Include(e => e.Venta)
                .Include(e => e.MetodoPago)
                .Select(e => new SelectListItem { Value = e.PagoVentaId.ToString(), Text = $"{e.Venta.Folio} - {e.MetodoPago.Nombre} (${e.Importe:N2})" })
                .ToListAsync(),
            nameof(Factura) => await _context.Factura.AsNoTracking()
                .OrderByDescending(e => e.FechaEmision)
                .Select(e => new SelectListItem { Value = e.FacturaId.ToString(), Text = $"{e.Serie}-{e.Folio} (${e.Total:N2})" })
                .ToListAsync(),
            nameof(CampanaPromocional) => await _context.CampanaPromocional.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.CampanaPromocionalId.ToString(), Text = $"{e.CodigoCampana} - {e.Nombre}" })
                .ToListAsync(),
            nameof(ReglaDescuento) => await _context.ReglaDescuento.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.ReglaDescuentoId.ToString(), Text = $"{e.CodigoRegla} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Promocion) => await _context.Promocion.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.PromocionId.ToString(), Text = $"{e.CodigoPromocion} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Cupon) => await _context.Cupon.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.CuponId.ToString(), Text = $"{e.Codigo} - {e.Nombre}" })
                .ToListAsync(),
            nameof(EstadoPedido) => await _context.EstadoPedido.AsNoTracking()
                .OrderBy(e => e.OrdenVisual)
                .Select(e => new SelectListItem { Value = e.EstadoPedidoId.ToString(), Text = $"{e.CodigoEstado} - {e.NombreEstado}" })
                .ToListAsync(),
            nameof(Pedido) => await _context.Pedido.AsNoTracking()
                .OrderByDescending(e => e.FechaPedido)
                .Select(e => new SelectListItem { Value = e.PedidoId.ToString(), Text = $"{e.NumeroPedido} (${e.Total:N2})" })
                .ToListAsync(),
            nameof(DetallePedido) => await _context.DetallePedido.AsNoTracking()
                .Include(e => e.Pedido)
                .Include(e => e.Producto)
                .Select(e => new SelectListItem { Value = e.DetallePedidoId.ToString(), Text = $"{e.Pedido.NumeroPedido} L{e.NumeroLinea} - {e.Producto.Sku}" })
                .ToListAsync(),
            nameof(Entrega) => await _context.Entrega.AsNoTracking()
                .OrderByDescending(e => e.FechaAsignacion)
                .Select(e => new SelectListItem { Value = e.EntregaId.ToString(), Text = $"{e.CodigoSeguimiento} ({e.EstadoEntrega})" })
                .ToListAsync(),
            nameof(TipoVehiculo) => await _context.TipoVehiculo.AsNoTracking()
                .OrderBy(e => e.NombreTipoVehiculo)
                .Select(e => new SelectListItem { Value = e.TipoVehiculoId.ToString(), Text = $"{e.CodigoTipoVehiculo} - {e.NombreTipoVehiculo}" })
                .ToListAsync(),
            nameof(Vehiculo) => await _context.Vehiculo.AsNoTracking()
                .OrderBy(e => e.Placa)
                .Select(e => new SelectListItem { Value = e.VehiculoId.ToString(), Text = $"{e.Placa} - {e.Marca} {e.Modelo}".Trim() })
                .ToListAsync(),
            nameof(Repartidor) => await _context.Repartidor.AsNoTracking()
                .Include(e => e.Empleado)
                .Select(e => new SelectListItem { Value = e.RepartidorId.ToString(), Text = $"{e.CodigoRepartidor} - {e.Empleado.Nombres} {e.Empleado.ApellidoPaterno}" })
                .ToListAsync(),
            nameof(RutaEntrega) => await _context.RutaEntrega.AsNoTracking()
                .OrderByDescending(e => e.FechaRuta)
                .Select(e => new SelectListItem { Value = e.RutaEntregaId.ToString(), Text = $"{e.NumeroRuta} ({e.EstadoRuta})" })
                .ToListAsync(),
            nameof(TipoDevolucion) => await _context.TipoDevolucion.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.TipoDevolucionId.ToString(), Text = $"{e.CodigoTipo} - {e.Nombre}" })
                .ToListAsync(),
            nameof(MotivoDevolucion) => await _context.MotivoDevolucion.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.MotivoDevolucionId.ToString(), Text = $"{e.CodigoMotivo} - {e.Nombre}" })
                .ToListAsync(),
            nameof(EstadoDevolucion) => await _context.EstadoDevolucion.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.EstadoDevolucionId.ToString(), Text = $"{e.CodigoEstado} - {e.Nombre}" })
                .ToListAsync(),
            nameof(MetodoReembolso) => await _context.MetodoReembolso.AsNoTracking()
                .OrderBy(e => e.Nombre)
                .Select(e => new SelectListItem { Value = e.MetodoReembolsoId.ToString(), Text = $"{e.CodigoMetodo} - {e.Nombre}" })
                .ToListAsync(),
            nameof(Devolucion) => await _context.Devolucion.AsNoTracking()
                .OrderByDescending(e => e.FechaSolicitud)
                .Select(e => new SelectListItem { Value = e.DevolucionId.ToString(), Text = e.NumeroDevolucion })
                .ToListAsync(),
            nameof(DetalleDevolucion) => await _context.DetalleDevolucion.AsNoTracking()
                .Include(e => e.Devolucion)
                .Include(e => e.Producto)
                .Select(e => new SelectListItem { Value = e.DetalleDevolucionId.ToString(), Text = $"{e.Devolucion.NumeroDevolucion} - {e.Producto.Sku}" })
                .ToListAsync(),
            nameof(Reembolso) => await _context.Reembolso.AsNoTracking()
                .OrderByDescending(e => e.FechaSolicitud)
                .Select(e => new SelectListItem { Value = e.ReembolsoId.ToString(), Text = $"{e.NumeroReembolso} (${e.Importe:N2})" })
                .ToListAsync(),
            nameof(UsuarioSistema) => await _context.UsuarioSistema.AsNoTracking()
                .OrderBy(e => e.NombreUsuario)
                .Select(e => new SelectListItem { Value = e.UsuarioSistemaId.ToString(), Text = $"{e.NombreUsuario} ({e.Correo})" })
                .ToListAsync(),
            nameof(RolSistema) => await _context.RolSistema.AsNoTracking()
                .OrderBy(e => e.NombreRol)
                .Select(e => new SelectListItem { Value = e.RolSistemaId.ToString(), Text = $"{e.CodigoRol} - {e.NombreRol}" })
                .ToListAsync(),
            nameof(PermisoSistema) => await _context.PermisoSistema.AsNoTracking()
                .OrderBy(e => e.CodigoPermiso)
                .Select(e => new SelectListItem { Value = e.PermisoSistemaId.ToString(), Text = $"{e.CodigoPermiso} - {e.NombrePermiso}" })
                .ToListAsync(),
            nameof(TipoIncidencia) => await _context.TipoIncidencia.AsNoTracking()
                .OrderBy(e => e.NombreTipoIncidencia)
                .Select(e => new SelectListItem { Value = e.TipoIncidenciaId.ToString(), Text = $"{e.CodigoTipoIncidencia} - {e.NombreTipoIncidencia}" })
                .ToListAsync(),
            _ => []
        };

        return new SelectList(items, "Value", "Text", selectedValue?.ToString());
    }
}

/// <summary>
/// Helpers de presentación en español para las vistas CRUD autogeneradas.
/// </summary>
public static class CatalogoDisplay
{
    private static readonly Dictionary<string, string> Acentos = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Codigo"] = "Código",
        ["Numero"] = "Número",
        ["Direccion"] = "Dirección",
        ["Descripcion"] = "Descripción",
        ["Telefono"] = "Teléfono",
        ["Pais"] = "País",
        ["Region"] = "Región",
        ["Metodo"] = "Método",
        ["Campana"] = "Campaña",
        ["Promocion"] = "Promoción",
        ["Anio"] = "Año",
        ["Contrasena"] = "Contraseña",
        ["Operacion"] = "Operación",
        ["Devolucion"] = "Devolución",
        ["Autorizacion"] = "Autorización",
        ["Inspeccion"] = "Inspección",
        ["Recepcion"] = "Recepción",
        ["Asignacion"] = "Asignación",
        ["Ubicacion"] = "Ubicación",
        ["Observacion"] = "Observación",
        ["Observaciones"] = "Observaciones",
        ["Informacion"] = "Información",
        ["Facturacion"] = "Facturación",
        ["Validacion"] = "Validación",
        ["Resolucion"] = "Resolución",
        ["Condicion"] = "Condición",
        ["Presentacion"] = "Presentación",
        ["Conversion"] = "Conversión",
        ["Verificacion"] = "Verificación",
        ["Inscripcion"] = "Inscripción",
        ["Contratacion"] = "Contratación",
        ["Actualizacion"] = "Actualización",
        ["Creacion"] = "Creación",
        ["Reabastecimiento"] = "Reabastecimiento",
        ["Vehiculo"] = "Vehículo",
        ["Almacen"] = "Almacén",
        ["Categoria"] = "Categoría",
        ["Subcategoria"] = "Subcategoría",
        ["Bitacora"] = "Bitácora",
        ["Auditoria"] = "Auditoría",
        ["Termino"] = "Término",
        ["Limite"] = "Límite",
        ["Minimo"] = "Mínimo",
        ["Maximo"] = "Máximo",
        ["Minima"] = "Mínima",
        ["Maxima"] = "Máxima",
        ["Ultimo"] = "Último",
        ["Ultima"] = "Última",
        ["Sesion"] = "Sesión",
        ["Exito"] = "Éxito",
        ["Politica"] = "Política",
        ["Dia"] = "Día",
        ["Dias"] = "Días",
        ["Credito"] = "Crédito",
        ["Area"] = "Área",
        ["Linea"] = "Línea",
        ["Kilometros"] = "Kilómetros"
    };

    public static string Etiqueta(string? nombrePropiedad)
    {
        if (string.IsNullOrWhiteSpace(nombrePropiedad))
            return string.Empty;

        var limpio = nombrePropiedad.EndsWith("Id", StringComparison.Ordinal) && nombrePropiedad.Length > 2
            ? nombrePropiedad[..^2]
            : nombrePropiedad;

        var palabras = new List<string>();
        var inicio = 0;
        for (var i = 1; i < limpio.Length; i++)
        {
            if (char.IsUpper(limpio[i]) && !char.IsUpper(limpio[i - 1]))
            {
                palabras.Add(limpio[inicio..i]);
                inicio = i;
            }
        }
        palabras.Add(limpio[inicio..]);

        for (var i = 0; i < palabras.Count; i++)
        {
            var palabra = palabras[i];
            if (Acentos.TryGetValue(palabra, out var acentuada))
            {
                palabras[i] = i == 0 ? acentuada : acentuada.ToLowerInvariant();
            }
            else if (i > 0 && !palabra.Equals("SKU", StringComparison.OrdinalIgnoreCase)
                             && !palabra.Equals("RFC", StringComparison.OrdinalIgnoreCase)
                             && !palabra.Equals("UUID", StringComparison.OrdinalIgnoreCase)
                             && !palabra.Equals("ISO2", StringComparison.OrdinalIgnoreCase)
                             && !palabra.Equals("ISO3", StringComparison.OrdinalIgnoreCase)
                             && !palabra.Equals("IP", StringComparison.OrdinalIgnoreCase))
            {
                palabras[i] = palabra.ToLowerInvariant();
            }
        }

        return string.Join(" ", palabras);
    }

    public static string Texto(object? entidad)
    {
        if (entidad is null) return "—";

        return entidad switch
        {
            Empresa e => $"{e.RazonSocial}",
            TipoSucursal ts => $"{ts.CodigoTipo} - {ts.Nombre}",
            Sucursal s => $"{s.CodigoSucursal} - {s.Nombre}",
            Region r => $"{r.CodigoRegion} - {r.Nombre}",
            ZonaOperativa z => $"{z.CodigoZona} - {z.Nombre}",
            Departamento d => $"{d.CodigoDepartamento} - {d.Nombre}",
            Puesto p => $"{p.CodigoPuesto} - {p.Nombre}",
            Empleado emp => $"{emp.NumeroEmpleado} - {emp.NombreCompleto}",
            Pais pa => $"{pa.CodigoIso2} - {pa.Nombre}",
            Estado es => $"{es.ClaveEstado} - {es.Nombre}",
            Municipio mu => mu.Nombre,
            CodigoPostal cp => $"{cp.Codigo} ({cp.Localidad})",
            Colonia col => col.Nombre,
            TipoDireccion td => $"{td.CodigoTipoDireccion} - {td.Nombre}",
            Direccion dir => $"{dir.Calle} {dir.NumeroExterior}".Trim(),
            TipoCliente tc => $"{tc.Codigo} - {tc.Nombre}",
            Cliente cl => $"{cl.CodigoCliente} - {cl.NombreCompleto}",
            ProgramaLealtad pl => $"{pl.Codigo} - {pl.Nombre}",
            NivelLealtad nl => $"{nl.Codigo} - {nl.Nombre}",
            CategoriaProducto cat => $"{cat.CodigoCategoria} - {cat.Nombre}",
            SubcategoriaProducto sub => $"{sub.CodigoSubcategoria} - {sub.Nombre}",
            Marca ma => $"{ma.CodigoMarca} - {ma.Nombre}",
            UnidadMedida um => $"{um.Abreviatura} - {um.Nombre}",
            Producto pr => $"{pr.Sku} - {pr.Nombre}",
            Impuesto imp => $"{imp.CodigoImpuesto} ({imp.TasaPorcentaje:0.##}%)",
            ListaPrecio lp => $"{lp.CodigoLista} - {lp.Nombre}",
            Proveedor pv => pv.NombreComercial ?? pv.RazonSocial,
            OrdenCompra oc => $"{oc.NumeroOrden} ({oc.Estado})",
            RecepcionCompra rc => $"{rc.NumeroRecepcion} ({rc.Estado})",
            TipoAlmacen ta => $"{ta.CodigoTipoAlmacen} - {ta.NombreTipoAlmacen}",
            Almacen al => $"{al.CodigoAlmacen} - {al.Nombre}",
            Caja ca => $"{ca.NumeroCaja}",
            TerminalPago tp => $"{tp.NumeroTerminal}",
            TurnoCaja tu => $"Turno #{tu.TurnoCajaId} ({tu.EstadoTurno})",
            MetodoPago mp => $"{mp.CodigoMetodo} - {mp.Nombre}",
            Venta v => $"{v.Folio} (${v.Total:N2})",
            Factura f => $"{f.Serie}-{f.Folio}",
            CampanaPromocional cp => $"{cp.CodigoCampana} - {cp.Nombre}",
            ReglaDescuento rd => $"{rd.CodigoRegla} - {rd.Nombre}",
            Promocion pm => $"{pm.CodigoPromocion} - {pm.Nombre}",
            Cupon cu => $"{cu.Codigo} - {cu.Nombre}",
            EstadoPedido ep => $"{ep.CodigoEstado} - {ep.NombreEstado}",
            Pedido pe => $"{pe.NumeroPedido} (${pe.Total:N2})",
            Entrega en => $"{en.CodigoSeguimiento} ({en.EstadoEntrega})",
            TipoVehiculo tv => $"{tv.CodigoTipoVehiculo} - {tv.NombreTipoVehiculo}",
            Vehiculo ve => $"{ve.Placa} {ve.Marca}".Trim(),
            Repartidor rep => rep.CodigoRepartidor,
            RutaEntrega ru => $"{ru.NumeroRuta} ({ru.EstadoRuta})",
            TipoDevolucion td => $"{td.CodigoTipo} - {td.Nombre}",
            MotivoDevolucion md => $"{md.CodigoMotivo} - {md.Nombre}",
            EstadoDevolucion ed => $"{ed.CodigoEstado} - {ed.Nombre}",
            MetodoReembolso mr => $"{mr.CodigoMetodo} - {mr.Nombre}",
            Devolucion dv => dv.NumeroDevolucion,
            Reembolso rb => $"{rb.NumeroReembolso} (${rb.Importe:N2})",
            UsuarioSistema u => $"{u.NombreUsuario}",
            RolSistema rs => $"{rs.CodigoRol} - {rs.NombreRol}",
            PermisoSistema ps => $"{ps.CodigoPermiso} - {ps.NombrePermiso}",
            TipoIncidencia ti => $"{ti.CodigoTipoIncidencia} - {ti.NombreTipoIncidencia}",
            SolicitudReabastecimiento sr => $"{sr.Folio} ({sr.Estado})",
            _ => ObtenerTextoPorReflexion(entidad)
        };
    }

    private static string ObtenerTextoPorReflexion(object entidad)
    {
        var tipo = entidad.GetType();
        foreach (var candidato in new[] { "Nombre", "NombreRol", "NombreEstado", "Folio", "NumeroPedido", "NumeroOrden", "Codigo", "Asunto" })
        {
            var prop = tipo.GetProperty(candidato, BindingFlags.Public | BindingFlags.Instance);
            if (prop?.GetValue(entidad) is string val && !string.IsNullOrWhiteSpace(val))
            {
                return val;
            }
        }
        return entidad.ToString() ?? "—";
    }
}

/// <summary>
/// Aplica búsqueda de texto y paginación en SQL sobre cualquier DbSet.
/// </summary>
public static class CrudQueryHelper
{
    public static async Task<(List<T> Items, int TotalRegistros, int PaginaActual, int TotalPaginas)> PaginarAsync<T>(
        IQueryable<T> query,
        string? buscar,
        string pkName,
        int pagina = 1,
        int tamanoPagina = 15) where T : class
    {
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var term = buscar.Trim();
            var param = Expression.Parameter(typeof(T), "e");
            Expression? filtro = null;

            // Buscar en todas las columnas string de la entidad (traducible a SQL)
            var propsTexto = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.PropertyType == typeof(string) && p.CanRead && p.GetMethod?.IsVirtual != true)
                .ToList();

            var containsMethod = typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;
            var termExpr = Expression.Constant(term);

            foreach (var prop in propsTexto)
            {
                var propAccess = Expression.Property(param, prop);
                var notNull = Expression.NotEqual(propAccess, Expression.Constant(null, typeof(string)));
                var containsCall = Expression.Call(propAccess, containsMethod, termExpr);
                var cond = Expression.AndAlso(notNull, containsCall);
                filtro = filtro is null ? cond : Expression.OrElse(filtro, cond);
            }

            if (int.TryParse(term, out var idBuscado))
            {
                var pkProp = typeof(T).GetProperty(pkName);
                if (pkProp is not null && pkProp.PropertyType == typeof(int))
                {
                    var pkMatch = Expression.Equal(Expression.Property(param, pkProp), Expression.Constant(idBuscado));
                    filtro = filtro is null ? pkMatch : Expression.OrElse(filtro, pkMatch);
                }
            }

            if (filtro is not null)
            {
                var lambda = Expression.Lambda<Func<T, bool>>(filtro, param);
                query = query.Where(lambda);
            }
        }

        // Ordenar por PK descendente para mostrar primero registros más recientes
        var pOrder = Expression.Parameter(typeof(T), "e");
        var pkInfo = typeof(T).GetProperty(pkName);
        if (pkInfo is not null)
        {
            var keySelector = Expression.Lambda(Expression.Property(pOrder, pkInfo), pOrder);
            var orderMethod = typeof(Queryable).GetMethods()
                .First(m => m.Name == nameof(Queryable.OrderByDescending) && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(T), pkInfo.PropertyType);
            query = (IQueryable<T>)orderMethod.Invoke(null, [query, keySelector])!;
        }

        var totalRegistros = await query.CountAsync();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(totalRegistros / (double)tamanoPagina));
        var paginaActual = Math.Clamp(pagina, 1, totalPaginas);

        var items = await query
            .Skip((paginaActual - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync();

        return (items, totalRegistros, paginaActual, totalPaginas);
    }
}
