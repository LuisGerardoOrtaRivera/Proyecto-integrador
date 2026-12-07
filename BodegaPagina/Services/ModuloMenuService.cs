namespace BodegaPagina.Services;

public record ModuloTablaItem(string NombreTabla, string Etiqueta, string Controlador);

public record ModuloGrupoMenu(string Id, string Titulo, string IconoBootstrap, IReadOnlyList<ModuloTablaItem> Tablas);

/// <summary>
/// Catálogo modular para agrupar las 93 tablas de llave simple del CRUD administrativo
/// en 11 módulos de negocio dentro del menú lateral.
/// </summary>
public static class ModuloMenuCatalogo
{
    public static IReadOnlyList<ModuloGrupoMenu> Modulos { get; } =
    [
        new("org", "Organización y RRHH", "bi-building", [
            new("Empresa", "Empresas", "Empresas"),
            new("TipoSucursal", "Tipos de sucursal", "TipoSucursales"),
            new("Sucursal", "Sucursales", "Sucursales"),
            new("Region", "Regiones", "Regiones"),
            new("ZonaOperativa", "Zonas operativas", "ZonaOperativas"),
            new("Departamento", "Departamentos", "Departamentos"),
            new("Puesto", "Puestos", "Puestos"),
            new("Empleado", "Empleados", "Empleados")
        ]),
        new("geo", "Geografía y Cobertura", "bi-geo-alt", [
            new("Pais", "Países", "Paises"),
            new("Estado", "Estados", "Estados"),
            new("Municipio", "Municipios", "Municipios"),
            new("CodigoPostal", "Códigos postales", "CodigosPostales"),
            new("Colonia", "Colonias", "Colonias"),
            new("TipoDireccion", "Tipos de dirección", "TiposDireccion"),
            new("Direccion", "Direcciones", "Direcciones"),
            new("ClienteDireccion", "Direcciones de clientes", "ClienteDirecciones"),
            new("EmpleadoDireccion", "Direcciones de empleados", "EmpleadoDirecciones"),
            new("ZonaEntrega", "Zonas de entrega", "ZonasEntrega")
        ]),
        new("cli", "Clientes y Lealtad", "bi-people", [
            new("TipoCliente", "Tipos de cliente", "TiposCliente"),
            new("Cliente", "Clientes", "Clientes"),
            new("ClienteTelefono", "Teléfonos de clientes", "ClienteTelefonos"),
            new("ClienteCorreo", "Correos de clientes", "ClienteCorreos"),
            new("ProgramaLealtad", "Programas de lealtad", "ProgramasLealtad"),
            new("NivelLealtad", "Niveles de lealtad", "NivelesLealtad"),
            new("ClienteProgramaLealtad", "Membresías de lealtad", "ClienteProgramasLealtad"),
            new("MovimientoPuntos", "Movimientos de puntos", "MovimientosPuntos"),
            new("ClienteCupon", "Cupones de clientes", "ClienteCupones")
        ]),
        new("cat", "Catálogo y Precios", "bi-tags", [
            new("CategoriaProducto", "Categorías de producto", "CategoriasProducto"),
            new("SubcategoriaProducto", "Subcategorías", "SubcategoriasProducto"),
            new("Marca", "Marcas", "Marcas"),
            new("UnidadMedida", "Unidades de medida", "UnidadesMedida"),
            new("Producto", "Productos", "Productos"),
            new("CodigoBarrasProducto", "Códigos de barras", "CodigosBarrasProducto"),
            new("PresentacionProducto", "Presentaciones", "PresentacionesProducto"),
            new("Impuesto", "Impuestos", "Impuestos"),
            new("ListaPrecio", "Listas de precios", "ListasPrecio"),
            new("PrecioProducto", "Precios de producto", "PreciosProducto"),
            new("HistorialPrecio", "Historial de precios", "HistorialPrecios")
        ]),
        new("comp", "Proveedores y Compras", "bi-truck", [
            new("Proveedor", "Proveedores", "Proveedores"),
            new("ContactoProveedor", "Contactos de proveedor", "ContactosProveedor"),
            new("ProductoProveedor", "Productos por proveedor", "ProductosProveedor"),
            new("OrdenCompra", "Órdenes de compra", "OrdenesCompra"),
            new("DetalleOrdenCompra", "Detalle órdenes compra", "DetallesOrdenCompra"),
            new("RecepcionCompra", "Recepciones de compra", "RecepcionesCompra"),
            new("DetalleRecepcion", "Detalle recepciones", "DetallesRecepcion")
        ]),
        new("inv", "Inventario y Almacenes", "bi-boxes", [
            new("TipoAlmacen", "Tipos de almacén", "TiposAlmacen"),
            new("Almacen", "Almacenes", "Almacenes"),
            new("Inventario", "Inventario", "Inventarios"),
            new("MovimientoInventario", "Movimientos de inventario", "MovimientosInventario"),
            new("ConteoInventario", "Conteos de inventario", "ConteosInventario"),
            new("SolicitudReabastecimiento", "Solicitudes de reabastecimiento", "SolicitudesReabastecimiento"),
            new("DetalleSolicitudReabastecimiento", "Detalle solicitudes reab.", "DetallesSolicitudReabastecimiento")
        ]),
        new("vta", "Caja y Ventas", "bi-cash-register", [
            new("Caja", "Cajas", "Cajas"),
            new("TerminalPago", "Terminales de pago", "TerminalesPago"),
            new("TurnoCaja", "Turnos de caja", "TurnosCajaCrud"),
            new("MetodoPago", "Métodos de pago", "MetodosPago"),
            new("Venta", "Ventas", "Ventas"),
            new("DetalleVenta", "Detalles de venta", "DetallesVenta"),
            new("PagoVenta", "Pagos de venta", "PagosVenta"),
            new("Factura", "Facturas", "Facturas")
        ]),
        new("prom", "Promociones y Campañas", "bi-megaphone", [
            new("CampanaPromocional", "Campañas promocionales", "CampanasPromocionales"),
            new("CampanaProducto", "Productos en campaña", "CampanaProductos"),
            new("ReglaDescuento", "Reglas de descuento", "ReglasDescuento"),
            new("Promocion", "Promociones", "Promociones"),
            new("PromocionReglaDescuento", "Reglas por promoción", "PromocionesReglaDescuento"),
            new("Cupon", "Cupones", "Cupones")
        ]),
        new("ped", "Pedidos y Entregas", "bi-box-seam", [
            new("EstadoPedido", "Estados de pedido", "EstadosPedido"),
            new("Pedido", "Pedidos", "Pedidos"),
            new("DetallePedido", "Detalles de pedido", "DetallesPedido"),
            new("HistorialEstadoPedido", "Historial estados pedido", "HistorialEstadosPedido"),
            new("Entrega", "Entregas", "Entregas"),
            new("TipoVehiculo", "Tipos de vehículo", "TiposVehiculo"),
            new("Vehiculo", "Vehículos", "Vehiculos"),
            new("Repartidor", "Repartidores", "Repartidores"),
            new("RutaEntrega", "Rutas de entrega", "RutasEntrega"),
            new("ParadaRuta", "Paradas de ruta", "ParadasRuta"),
            new("SeguimientoEntrega", "Seguimiento de entregas", "SeguimientosEntrega")
        ]),
        new("dev", "Devoluciones y Reembolsos", "bi-arrow-return-left", [
            new("TipoDevolucion", "Tipos de devolución", "TiposDevolucion"),
            new("MotivoDevolucion", "Motivos de devolución", "MotivosDevolucion"),
            new("EstadoDevolucion", "Estados de devolución", "EstadosDevolucion"),
            new("MetodoReembolso", "Métodos de reembolso", "MetodosReembolso"),
            new("Devolucion", "Devoluciones", "Devoluciones"),
            new("DetalleDevolucion", "Detalles de devolución", "DetallesDevolucion"),
            new("InspeccionDevolucion", "Inspecciones devolución", "InspeccionesDevolucion"),
            new("AutorizacionDevolucion", "Autorizaciones devolución", "AutorizacionesDevolucion"),
            new("Reembolso", "Reembolsos", "Reembolsos"),
            new("AjusteInventarioDevolucion", "Ajustes inventario dev.", "AjustesInventarioDevolucion")
        ]),
        new("seg", "Seguridad, Auditoría e Incidencias", "bi-shield-lock", [
            new("UsuarioSistema", "Usuarios del sistema", "UsuariosSistema"),
            new("RolSistema", "Roles del sistema", "RolesSistema"),
            new("PermisoSistema", "Permisos del sistema", "PermisosSistema"),
            new("BitacoraAuditoria", "Bitácora de auditoría", "BitacorasAuditoria"),
            new("TipoIncidencia", "Tipos de incidencia", "TiposIncidencia"),
            new("Incidencia", "Incidencias", "Incidencias")
        ])
    ];
}
