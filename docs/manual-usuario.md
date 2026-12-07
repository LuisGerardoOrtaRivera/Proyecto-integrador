# Manual de usuario de Bodegamax

Este manual describe las pantallas y acciones disponibles en la versión actual. Se requiere que la aplicación esté conectada a una base SQL Server compatible y que una persona administradora haya creado o habilitado la cuenta del usuario. No existe registro público de cuentas.

## 1. Acceder al sistema

1. Abre en el navegador la dirección de la instancia. En la demostración local suele ser `http://localhost:5000`; en otro equipo de la LAN utiliza `http://<IP-del-servidor>:5000`.
2. En **Usuario o correo**, escribe tu nombre de usuario o dirección de correo registrada.
3. Escribe tu contraseña y, si corresponde, marca **Recordarme**.
4. Selecciona **Iniciar sesión**. Si los datos no son válidos o la cuenta está inactiva, solicita apoyo a la persona administradora; no hay recuperación pública de contraseña.

La sesión normal dura hasta 8 horas; si se marca **Recordarme**, la cookie persistente se configura hasta por 7 días. Al terminar, pulsa **Salir** en la parte superior.

## 2. Inicio y navegación

Al iniciar sesión aparece el dashboard con conteos de sucursales, productos, cuentas de usuario y pedidos, además de los grupos del menú. En una pantalla grande, el menú se muestra en la barra lateral; en teléfono o tableta, se abre desde el botón de menú.

Las opciones disponibles dependen del rol. El menú **Seguridad y Auditoría** y la sección **Catálogos CRUD** están reservados a `ADMIN`. Si una ruta requiere un rol que no tienes, el sistema muestra acceso denegado (403); solicita a la persona administradora que revise tu rol.

Los grupos del catálogo administrativo organizan registros por tema: Organización y RRHH; Geografía y Cobertura; Clientes y Lealtad; Catálogo y Precios; Proveedores y Compras; Inventario y Almacenes; Caja y Ventas; Promociones y Campañas; Pedidos y Entregas; Devoluciones y Reembolsos; y Seguridad, Auditoría e Incidencias.

## 3. Consultar el catálogo de productos

1. Abre **Catálogo de Productos**.
2. Escribe un nombre, SKU o código de barras, o filtra por marca y categoría.
3. Pulsa **Buscar** y navega las páginas de resultados si hay más registros.
4. Selecciona **Detalle** para consultar unidad de medida, clasificación, estado, precio vigente de la lista `GENERAL`, impuestos y códigos de barras disponibles.

Esta pantalla es de consulta. Si no aparece un precio, revisa con la persona administradora que exista una única lista `GENERAL` activa y vigente, y que el producto tenga un precio vigente.

## 4. Consultar existencias y movimientos

### Existencias

1. Abre **Inventario**.
2. Selecciona, opcionalmente, una sucursal o un almacén y pulsa **Filtrar**.
3. Revisa las columnas **Existencia**, **Reservada** y **Disponible**. Disponible se calcula como existencia menos cantidad reservada; la etiqueta de reorden indica si la cantidad está en o bajo el punto de reorden.
4. Usa **Limpiar** para volver a la consulta general y los controles de paginación para avanzar.

### Movimientos

1. Desde inventario, selecciona **Consultar movimientos**.
2. Filtra por sucursal, almacén, nombre/SKU/motivo, tipo de movimiento y fechas.
3. Pulsa **Filtrar** para consultar fecha, cantidad, existencias anterior/posterior y motivo; **Limpiar** borra los filtros.

Ambas vistas operativas son de solo lectura: no se pueden crear ajustes o movimientos desde ellas.

## 5. Consultar pedidos e incidencias

### Pedidos

1. Abre **Pedidos e Incidencias**.
2. Busca por número de pedido o cliente y, opcionalmente, filtra por estado.
3. Selecciona **Detalle** para revisar cliente, sucursal, artículos, importes e historial.
4. En **Cambiar estado**, elige un estado activo distinto, añade un comentario opcional y pulsa **Guardar cambio**. El cambio queda registrado en el historial con usuario y fecha.

### Incidencias

1. Desde pedidos, pulsa **Ver incidencias**.
2. Busca por asunto, descripción, tipo o número de pedido y filtra por estado.
3. Para una incidencia existente, selecciona un estado admitido (`Abierta`, `EnProceso`, `Resuelta`, `Cerrada` o `Cancelada`) y pulsa **Guardar estado**.

La pantalla de incidencias consulta y actualiza el estado de registros existentes; no ofrece una acción para crear una incidencia nueva.

## 6. Administrar registros (rol `ADMIN`)

1. En la barra lateral, expande **Catálogos CRUD** y selecciona el grupo y la entidad que deseas administrar.
2. En el listado, usa el campo de búsqueda y la paginación para localizar un registro.
3. Pulsa **Nuevo registro** para abrir el formulario. Completa los campos requeridos y las relaciones disponibles en listas desplegables; revisa los mensajes de validación y selecciona **Guardar**.
4. En la fila correspondiente, usa **Detalles** para consultar, **Editar** para actualizar y **Eliminar** para iniciar la baja. En la pantalla de confirmación, verifica cuidadosamente el registro antes de confirmar la eliminación.

Respeta las relaciones y reglas del negocio. Una eliminación física puede ser rechazada por SQL Server si existen registros dependientes; no elimines información de producción sin autorización y respaldo. Algunos datos puente o de llave compuesta se editan desde la entidad principal, no como una tabla independiente.

## 7. Administrar usuarios y permisos

El rol `ADMIN` puede abrir **Seguridad y Auditoría** para buscar cuentas, crear usuarios, asignar roles, restablecer contraseñas, activar o desactivar cuentas, revisar roles y permisos y consultar la bitácora. Asigna solo los permisos necesarios y entrega contraseñas por un canal seguro. No compartas cuentas.

## 8. Opciones aún no operativas

El modelo contiene registros de ventas y turnos de caja, y el menú administrativo incluye CRUD para esas entidades. Sin embargo, esta versión no implementa el flujo de cobro/POS ni la operación completa para abrir y cerrar un turno. Si seleccionas **Punto de Venta (POS)** en el menú y ves un módulo pendiente, es el comportamiento esperado; no registres una venta suponiendo que ese CRUD equivale a cobrar una compra.

## 9. Ayuda ante problemas

- **No inicia la aplicación:** revisa que exista la configuración `ConnectionStrings:Bodega`, que SQL Server responda y que la base tenga el esquema requerido.
- **No aparece información o un precio:** verifica que la base esté poblada y que los registros estén activos y vigentes.
- **No puedes entrar a una sección:** pide revisar el estado de tu cuenta y los roles asignados.
- **No puedes eliminar un registro:** puede estar relacionado con otros datos; consulta a la persona responsable de la base antes de cambiar relaciones.

El repositorio no incluye un script para crear la base; revisa la [nota de base de datos](../database/README.md) y el [README](../README.md) antes de instalar. Para ver las relaciones resumidas, consulta los [diagramas](diagramas-er.md).

> **Seguridad:** la demostración usa HTTP en red local. No compartas credenciales ni expongas el servicio en redes públicas; una instalación productiva requiere HTTPS, políticas de acceso y configuración segura de SQL Server.
