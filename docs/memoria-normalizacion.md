# Memoria de normalización (1FN → BCNF) — Bodegamax

Base de datos `BodegaAurreraProyecto100_Prueba`: 100 tablas, 197 claves foráneas, 230 restricciones CHECK y 108 UNIQUE.

## 1. Método

1. Se verificaron de forma automática, sobre el esquema, las condiciones verificables por estructura (llaves primarias, columnas repetidas, llaves compuestas).
2. Se documentó el proceso de normalización con **tres casos demostrativos** (ventas, geografía y seguridad) que parten de una relación no normalizada y llegan a las tablas reales de la base.
3. Se analizaron las **7 tablas de llave primaria compuesta**, que son las únicas donde puede haber dependencias parciales.
4. Se declaran las **redundancias controladas** (atributos derivados) y se justifican.

## 2. Resultados verificados sobre el esquema

| Verificación | Resultado |
|---|---|
| Tablas con llave primaria definida | 100 de 100 |
| Tablas con llave primaria simple (sustituta) | 93 |
| Tablas con llave primaria compuesta | 7 |
| Columnas con grupos repetidos (`Telefono1`, `Telefono2`…) | 0. Las 3 columnas que terminan en dígito (`CodigoISO2`, `CodigoISO3`, `CapacidadVolumenM3`) son códigos estándar y una unidad de medida, no grupos repetidos |
| Tablas con llave simple y sin otra clave candidata (`UNIQUE`) | 16 |

**Primera forma normal (1FN).** Todas las tablas tienen llave primaria, los atributos son atómicos (tipos escalares) y no hay grupos repetidos en columnas. Los atributos multivaluados se resolvieron en tablas propias: `ClienteCorreo`, `ClienteTelefono`, `ContactoProveedor`, `CodigoBarrasProducto`, `ProductoCategoria`, entre otras.

**Segunda forma normal (2FN).** En las 93 tablas con llave primaria simple no pueden existir dependencias parciales, porque la llave tiene un solo atributo. Las 7 tablas de llave compuesta se analizan en la sección 4.

**Tercera forma normal (3FN) y BCNF.** Las dependencias entre entidades se resuelven con llaves foráneas: los atributos descriptivos viven en la tabla de la entidad que los determina (por ejemplo, el nombre de la marca solo está en `Marca`). Las claves de negocio (códigos, folios, SKU, RFC) están protegidas con restricciones `UNIQUE`, de modo que **todo determinante no trivial es una clave candidata**, que es la condición de BCNF. Las excepciones son los atributos derivados de la sección 5, que se declaran como redundancia controlada.

## 3. Casos demostrativos

### Caso A. Ventas

**Relación inicial (no normalizada).** Un ticket impreso con todos sus datos:

`TicketVenta(Folio, FechaHora, ClienteCodigo, ClienteNombre, TipoCliente, Sucursal, NumeroCaja, Cajero, MetodoPago, ImportePagado, Total, {SKU, NombreProducto, Marca, UnidadMedida, Cantidad, PrecioUnitario, Impuesto})`

El conjunto entre llaves es un grupo repetido: un ticket contiene varios productos.

**1FN.** Se elimina el grupo repetido separando las líneas:
- `TicketVenta(Folio, FechaHora, ClienteCodigo, ClienteNombre, TipoCliente, Sucursal, NumeroCaja, Cajero, MetodoPago, ImportePagado, Total)` con PK `Folio`.
- `LineaTicket(Folio, SKU, NombreProducto, Marca, UnidadMedida, Cantidad, PrecioUnitario, Impuesto)` con PK `(Folio, SKU)`.

**2FN.** En `LineaTicket`, `NombreProducto`, `Marca` y `UnidadMedida` dependen solo de `SKU` (parte de la llave): dependencia parcial. Se separan:
- `Producto(SKU, NombreProducto, Marca, UnidadMedida)`.
- `LineaTicket(Folio, SKU, Cantidad, PrecioUnitario, Impuesto)`.

**3FN.** En `TicketVenta` hay dependencias transitivas: `Folio → ClienteCodigo → ClienteNombre, TipoCliente`; `Folio → NumeroCaja → Sucursal`; `Folio → MetodoPago`; y en `Producto`, `SKU → Marca` y `SKU → UnidadMedida` descriptivos. Se separan en entidades propias.

**BCNF.** Cada tabla resultante tiene como determinantes únicamente sus claves (la sustituta `…ID` y las claves de negocio con `UNIQUE`: `Venta.Folio`, `Producto.SKU`, `Cliente.CodigoCliente`, `Caja(SucursalID, NumeroCaja)`).

**Resultado en la base de datos.**

| Relación del análisis | Tabla(s) real(es) |
|---|---|
| `TicketVenta` (cabecera) | `Venta` |
| `LineaTicket` | `DetalleVenta` |
| `Producto`, `Marca`, `UnidadMedida` | `Producto`, `Marca`, `UnidadMedida` |
| Cliente y su tipo | `Cliente`, `TipoCliente` |
| Caja, turno y cajero | `Caja`, `TurnoCaja`, `Empleado` |
| Sucursal | `Sucursal` |
| Método y pagos | `MetodoPago`, `PagoVenta` (una venta admite varios pagos) |

### Caso B. Geografía y direcciones

**Relación inicial.** `Domicilio(Calle, Numero, Colonia, CodigoPostal, Municipio, Estado, Pais)`.

**3FN.** Existe una cadena de dependencias transitivas: `Colonia → CodigoPostal`, `CodigoPostal → Municipio → Estado → Pais`. Se separa cada nivel en su tabla: `Pais`, `Estado`, `Municipio`, `CodigoPostal`, `Colonia` y `Direccion`, ligadas por llaves foráneas.

**Integridad adicional.** `Colonia` referencia a `CodigoPostal` con una llave foránea **compuesta** `(CodigoPostalID, MunicipioID)`, y `Direccion` referencia a `Colonia` con `(ColoniaID, CodigoPostalID)`. Así la base garantiza que una dirección no combine una colonia con un código postal o municipio que no le corresponden, sin duplicar datos.

### Caso C. Seguridad

**Relación inicial.** `UsuarioAcceso(Usuario, Correo, HashContrasena, Empleado, {Rol, {Permiso}})`, con grupos repetidos anidados (un usuario tiene varios roles y cada rol varios permisos).

**1FN → 3FN.** Se eliminan los grupos repetidos y se resuelven las relaciones muchos-a-muchos con tablas intermedias:
`UsuarioSistema`, `RolSistema`, `PermisoSistema`, `UsuarioRol` (usuario–rol, con vigencia) y `RolPermiso` (rol–permiso). Los datos del empleado no se copian: se referencian con `UsuarioSistema.EmpleadoID`.

**Seguridad de credenciales.** `HashContrasena` almacena únicamente el hash de la contraseña (PBKDF2 con sal en la aplicación ASP.NET Core; bcrypt con `pgcrypto` en el script de PostgreSQL), nunca el texto claro.

## 4. Tablas con llave primaria compuesta

| Tabla | Llave primaria | Atributos no clave | ¿Dependencia parcial? |
|---|---|---|---|
| `EmpleadoSucursal` | (EmpleadoID, SucursalID, FechaInicio) | FechaFin, EsPrincipal, MotivoAsignacion | No: describen la asignación completa (empleado, sucursal y periodo) |
| `EmpleadoDepartamento` | (EmpleadoID, DepartamentoID, FechaInicio) | PuestoID, FechaFin, TipoAsignacion | No: el puesto desempeñado depende de la asignación completa |
| `ProductoCategoria` | (ProductoID, CategoriaProductoID) | FechaAsignacion | No: fecha en que se asignó esa categoría a ese producto |
| `ProductoImpuesto` | (ProductoID, ImpuestoID, FechaInicioVigencia) | FechaFinVigencia, EsIncluidoEnPrecio | No: dependen del impuesto aplicado a ese producto en ese periodo |
| `ProductoPromocion` | (PromocionID, ProductoID) | DescuentoEspecifico, FechaAlta | No: el descuento aplica a esa pareja promoción–producto |
| `UsuarioRol` | (UsuarioSistemaID, RolSistemaID, FechaAsignacion) | AsignadoPorUsuarioSistemaID, FechaFin, Activo | No: describen esa asignación de rol |
| `RolPermiso` | (RolSistemaID, PermisoSistemaID) | FechaAsignacion, AsignadoPorUsuarioSistemaID | No: describen esa concesión de permiso |

Las 7 tablas cumplen 2FN. La fecha forma parte de la llave en las tablas históricas para permitir que el mismo par se asigne varias veces en el tiempo.

## 5. Redundancia controlada (atributos derivados)

Estrictamente, un atributo calculado a partir de otros no clave rompe la 3FN. En estos casos se conserva por razones de **integridad y de auditoría**, y la base obliga la coherencia con una restricción `CHECK`:

| Atributo | Fórmula garantizada por CHECK | Justificación |
|---|---|---|
| `Venta.Total` | `Subtotal − DescuentoTotal + ImpuestoTotal` | Un documento emitido debe conservar su total aunque cambien reglas posteriores |
| `DetalleVenta.TotalLinea` | `Cantidad × PrecioUnitario − Descuento + Impuesto` | Misma razón; evita recalcular en cada reporte |
| `Factura.Total` | `Subtotal + ImpuestoTotal` | Comprobante fiscal inmutable |
| `ConteoInventario.Diferencia` | `CantidadFisica − CantidadSistema` | Columna calculada y persistida; el motor la mantiene sin intervención |

Además, `DetalleVenta.PrecioUnitario` **no es redundancia**: guarda el precio vigente en el momento de la venta (dato histórico), distinto de `PrecioProducto`.

## 6. Puntos de diseño que conviene reconocer

- **Relación circular `Pedido` ↔ `Venta`.** `Pedido.VentaID` y `Venta.PedidoID` representan el mismo vínculo en ambos sentidos, lo que permite inconsistencias si no se mantienen sincronizados. Se mantienen ambas por conveniencia de consulta; la alternativa de diseño es conservar solo una.
- **`Incidencia` y `MovimientoInventario`** tienen varias llaves foráneas opcionales (referencia "polimórfica"), controladas con un `CHECK` de referencia única, a cambio de conservar integridad referencial real en lugar de una referencia genérica sin llave foránea.

## 7. Conclusión y alcance

El esquema cumple 1FN y 2FN por verificación estructural, y 3FN/BCNF por análisis de dependencias entre entidades, con las redundancias controladas de la sección 5. El análisis de BCNF se fundamenta en la identificación de determinantes y claves candidatas por tabla y en los casos demostrativos; no incluye el cálculo formal de la cerradura de dependencias funcionales para cada una de las 100 tablas.
