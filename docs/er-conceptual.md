# Diagramas entidad-relación conceptuales por módulo — Bodegamax

Notación **pata de gallo**: `‖` = exactamente uno, `○‖` = cero o uno, `○<` = cero o muchos. Las entidades débiles (dependen de su entidad padre) llevan doble borde. Los rombos naranjas representan relaciones muchos-a-muchos o ternarias con atributos propios (derivan de las 7 tablas de llave compuesta). Una flecha con triángulo hueco es una especialización (subtipo). Cada entidad muestra su llave primaria subrayada y sus atributos descriptivos; el signo `*` marca atributos con valor único. Las llaves foráneas se representan con las relaciones, no como atributos. Los verbos de las relaciones son genéricos (*tiene*, *contiene*, *registra*) y pueden ajustarse a un verbo más específico si el docente lo solicita.

Atributos **compuestos**: `Nombres + ApellidoPaterno + ApellidoMaterno` (Cliente, Empleado) y `Calle + NumeroExterior + NumeroInterior` (Direccion). Atributos **multivaluados** resueltos como entidad aparte: `ClienteCorreo`, `ClienteTelefono`, `CodigoBarrasProducto`, `ContactoProveedor`.

## 1. Organización y personal

![Diagrama E-R conceptual: Organización y personal](img/er-00.png)

**Relaciones con atributos propios (rombos):** `EmpleadoSucursal` (llave: EmpleadoID, SucursalID, FechaInicio); `EmpleadoDepartamento` (llave: EmpleadoID, DepartamentoID, FechaInicio)

**Referencias hacia otros módulos:**

- Sucursal.DireccionID → Direccion
- EmpleadoDireccion.DireccionID → Direccion
- EmpleadoDireccion.TipoDireccionID → TipoDireccion
- EmpleadoDepartamento.PuestoID → Puesto

## 2. Geografía y direcciones

![Diagrama E-R conceptual: Geografía y direcciones](img/er-01.png)

## 3. Clientes

![Diagrama E-R conceptual: Clientes](img/er-02.png)

**Referencias hacia otros módulos:**

- ClienteDireccion.DireccionID → Direccion
- ClienteDireccion.TipoDireccionID → TipoDireccion
- ClienteCupon.CuponID → Cupon
- ClienteCupon.VentaID → Venta
- ClienteProgramaLealtad.ProgramaLealtadID → ProgramaLealtad
- ClienteProgramaLealtad.NivelLealtadID → NivelLealtad

## 4. Catálogo y precios

![Diagrama E-R conceptual: Catálogo y precios](img/er-03.png)

**Relaciones con atributos propios (rombos):** `ProductoCategoria` (llave: ProductoID, CategoriaProductoID); `ProductoImpuesto` (llave: ProductoID, ImpuestoID, FechaInicioVigencia)

**Referencias hacia otros módulos:**

- Producto.UsuarioAltaID → UsuarioSistema
- HistorialPrecio.EmpleadoID → Empleado

## 5. Promociones y lealtad

![Diagrama E-R conceptual: Promociones y lealtad](img/er-04.png)

**Relaciones con atributos propios (rombos):** `ProductoPromocion` (llave: PromocionID, ProductoID)

**Referencias hacia otros módulos:**

- CampanaPromocional.UsuarioSistemaID → UsuarioSistema
- CampanaProducto.ProductoID → Producto
- MovimientoPuntos.ClienteProgramaLealtadID → ClienteProgramaLealtad
- MovimientoPuntos.VentaID → Venta
- ProductoPromocion.ProductoID → Producto

## 6. Compras y proveedores

![Diagrama E-R conceptual: Compras y proveedores](img/er-05.png)

**Referencias hacia otros módulos:**

- ProductoProveedor.ProductoID → Producto
- OrdenCompra.SucursalID → Sucursal
- OrdenCompra.SolicitanteEmpleadoID → Empleado
- OrdenCompra.AprobadorEmpleadoID → Empleado
- DetalleOrdenCompra.ProductoID → Producto
- RecepcionCompra.AlmacenID → Almacen
- RecepcionCompra.RecibidoPorEmpleadoID → Empleado

## 7. Inventario

![Diagrama E-R conceptual: Inventario](img/er-06.png)

**Referencias hacia otros módulos:**

- Almacen.SucursalID → Sucursal
- Inventario.ProductoID → Producto
- MovimientoInventario.ProductoID → Producto
- MovimientoInventario.UsuarioSistemaID → UsuarioSistema
- MovimientoInventario.DetalleRecepcionID → DetalleRecepcion
- MovimientoInventario.DetalleVentaID → DetalleVenta
- MovimientoInventario.DetallePedidoID → DetallePedido
- MovimientoInventario.DetalleDevolucionID → DetalleDevolucion
- ConteoInventario.ContadoPorEmpleadoID → Empleado
- SolicitudReabastecimiento.SolicitadoPorEmpleadoID → Empleado
- SolicitudReabastecimiento.UsuarioSistemaID → UsuarioSistema
- DetalleSolicitudReabastecimiento.ProductoID → Producto
- DetalleSolicitudReabastecimiento.DetalleOrdenCompraID → DetalleOrdenCompra

## 8. Ventas y caja

![Diagrama E-R conceptual: Ventas y caja](img/er-07.png)

**Referencias hacia otros módulos:**

- Venta.ClienteID → Cliente
- Venta.PedidoID → Pedido
- DetalleVenta.ProductoID → Producto
- Factura.ClienteID → Cliente
- Caja.SucursalID → Sucursal
- TurnoCaja.EmpleadoAperturaID → Empleado
- TurnoCaja.EmpleadoCierreID → Empleado

## 9. Pedidos y entregas

![Diagrama E-R conceptual: Pedidos y entregas](img/er-08.png)

**Referencias hacia otros módulos:**

- Pedido.ClienteID → Cliente
- Pedido.SucursalID → Sucursal
- Pedido.DireccionID → Direccion
- Pedido.VentaID → Venta
- DetallePedido.ProductoID → Producto
- DetallePedido.UnidadMedidaID → UnidadMedida
- HistorialEstadoPedido.UsuarioSistemaID → UsuarioSistema
- SeguimientoEntrega.UsuarioSistemaID → UsuarioSistema
- RutaEntrega.SucursalID → Sucursal
- ZonaEntrega.SucursalID → Sucursal
- ZonaEntrega.MunicipioID → Municipio
- ZonaEntrega.CodigoPostalID → CodigoPostal
- Repartidor.EmpleadoID → Empleado
- Vehiculo.SucursalID → Sucursal

## 10. Devoluciones e incidencias

![Diagrama E-R conceptual: Devoluciones e incidencias](img/er-09.png)

**Referencias hacia otros módulos:**

- Devolucion.VentaID → Venta
- Devolucion.PedidoID → Pedido
- Devolucion.ClienteID → Cliente
- Devolucion.SucursalID → Sucursal
- Devolucion.EmpleadoID → Empleado
- DetalleDevolucion.DetalleVentaID → DetalleVenta
- DetalleDevolucion.ProductoID → Producto
- InspeccionDevolucion.EmpleadoID → Empleado
- AutorizacionDevolucion.EmpleadoID → Empleado
- AjusteInventarioDevolucion.ProductoID → Producto
- AjusteInventarioDevolucion.AlmacenID → Almacen
- AjusteInventarioDevolucion.MovimientoInventarioID → MovimientoInventario
- Reembolso.PagoVentaID → PagoVenta
- Incidencia.UsuarioReportaID → UsuarioSistema
- Incidencia.UsuarioAsignadoID → UsuarioSistema
- Incidencia.CerradoPorUsuarioSistemaID → UsuarioSistema
- Incidencia.SucursalID → Sucursal
- Incidencia.OrdenCompraID → OrdenCompra
- Incidencia.RecepcionCompraID → RecepcionCompra
- Incidencia.AlmacenID → Almacen
- Incidencia.MovimientoInventarioID → MovimientoInventario
- Incidencia.VentaID → Venta
- Incidencia.PagoVentaID → PagoVenta
- Incidencia.FacturaID → Factura
- Incidencia.PedidoID → Pedido
- Incidencia.EntregaID → Entrega
- Incidencia.CampanaPromocionalID → CampanaPromocional

## 11. Seguridad y auditoría

![Diagrama E-R conceptual: Seguridad y auditoría](img/er-10.png)

**Relaciones con atributos propios (rombos):** `UsuarioRol` (llave: UsuarioSistemaID, RolSistemaID, FechaAsignacion); `RolPermiso` (llave: RolSistemaID, PermisoSistemaID)

**Referencias hacia otros módulos:**

- UsuarioSistema.EmpleadoID → Empleado
- RolPermiso.AsignadoPorUsuarioSistemaID → UsuarioSistema
