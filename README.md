# Bodegamax

**Sistema web de gestión para tiendas de descuento**, desarrollado con ASP.NET Core MVC, Entity Framework Core y SQL Server.

> **Alcance de esta versión:** incluye autenticación, consultas operativas y administración de registros. El repositorio no contiene el script SQL ni migraciones para crear la base de datos; se necesita una base SQL Server ya preparada y compatible con el modelo del proyecto. El punto de venta y la operación completa de turnos de caja siguen siendo trabajo pendiente.

## Datos del proyecto

| Dato | Estado |
| --- | --- |
| Equipo | Pendiente de confirmar por el equipo |
| Materia | Pendiente de confirmar |
| Fecha de entrega | Pendiente de confirmar |

Completa estos datos antes de entregar el proyecto; no se asignan nombres, materia ni fecha sin confirmación.

## Funcionalidades implementadas

- **Acceso y seguridad:** inicio de sesión con nombre de usuario o correo, autenticación por cookies y autorización por roles. El menú y las rutas de administración están restringidos al rol `ADMIN`.
- **Dashboard:** muestra conteos de sucursales, productos, usuarios y pedidos, además de los grupos del menú.
- **Catálogo de productos (consulta):** búsqueda por nombre, SKU o código de barras; filtros por marca y categoría; detalle con precio vigente de la lista `GENERAL`, impuestos y códigos de barras cuando hay datos vigentes.
- **Inventario (consulta de solo lectura):** existencias, cantidad reservada, disponible, punto de reorden y filtro por sucursal/almacén. El historial de movimientos admite filtros por producto, tipo y fechas. Estas pantallas no registran ajustes.
- **Pedidos e incidencias:** búsqueda y filtro de pedidos por estado, consulta del detalle e historial, cambio a otro estado activo con comentario opcional y registro del cambio. Las incidencias se pueden buscar, filtrar y cambiar entre los estados que admite la aplicación; esta pantalla no crea incidencias.
- **Seguridad y auditoría:** administración de cuentas, roles y permisos, restablecimiento de contraseña, activación/desactivación y consulta de bitácora.
- **Catálogos CRUD administrativos:** 93 tablas de llave simple agrupadas en 11 módulos; las tablas con llave compuesta se gestionan en las pantallas asociadas a sus entidades principales. El CRUD administra registros, pero no equivale a implementar cada flujo de negocio relacionado.

Los 11 grupos del menú son Organización y RRHH; Geografía y Cobertura; Clientes y Lealtad; Catálogo y Precios; Proveedores y Compras; Inventario y Almacenes; Caja y Ventas; Promociones y Campañas; Pedidos y Entregas; Devoluciones y Reembolsos; y Seguridad, Auditoría e Incidencias.

### Siguiente etapa

- Implementar el flujo de punto de venta: captura de artículos, cálculo/cobro de la venta y registro operativo asociado.
- Implementar la operación de caja, incluida la apertura y el cierre de turnos y sus validaciones.

El modelo de datos contiene entidades `Venta` y `TurnoCaja` y hay CRUD administrativo para esos registros. Eso no proporciona por sí solo una pantalla de cobro ni un flujo completo de apertura/cierre. El enlace de POS del menú puede llevar a la vista de módulo pendiente.

## Arquitectura

La aplicación usa MVC para atender solicitudes web; EF Core consulta y actualiza SQL Server usando el contexto `BodegaAurreraContext`.

```mermaid
flowchart LR
    U[Usuario] --> B[Navegador web]
    B -->|HTTP| MVC[ASP.NET Core MVC<br/>.NET 10]
    MVC --> EF[Entity Framework Core 10<br/>Proveedor SQL Server]
    EF --> DB[(SQL Server<br/>base existente)]
```

## Red local de demostración

El perfil HTTP configura Kestrel para escuchar en `0.0.0.0:5000`. Los equipos cliente deben poder alcanzar ese puerto en la red local; la aplicación, a su vez, necesita conectividad con SQL Server.

```mermaid
flowchart LR
    subgraph LAN[Red local de confianza]
        DEV[PC, tableta o teléfono] -->|HTTP :5000| APP
        subgraph HOST[Computadora servidor]
            APP[Bodegamax<br/>ASP.NET Core MVC]
            SQL[(SQL Server<br/>esquema ya provisionado)]
            APP -->|Conexión SQL| SQL
        end
    end
```

La configuración HTTP es para desarrollo o demostración en una red controlada; no publiques este servicio en Internet sin habilitar HTTPS y revisar firewall, autenticación y seguridad de la base de datos.

## Requisitos y puesta en marcha

- SDK de **.NET 10**.
- Una instancia de SQL Server accesible y una base con el esquema esperado por las entidades de `BodegaAurreraContext`.
- Una cuenta de base de datos con los permisos necesarios y usuarios de aplicación previamente configurados o creados por una persona administradora.

El archivo `appsettings.json` no incluye una cadena de conexión. Configura `ConnectionStrings:Bodega` en el entorno donde ejecutarás la aplicación. En PowerShell, para una instancia local de desarrollo:

```powershell
$env:ConnectionStrings__Bodega = "Server=localhost;Database=BaseBodegamax;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet run --project .\BodegaPagina\BodegaPagina.csproj --launch-profile http
```

Sustituye `BaseBodegamax` y los parámetros de autenticación por valores de tu entorno. No publiques contraseñas ni cadenas reales en el repositorio. `TrustServerCertificate=True` es solo una opción de desarrollo local; usa la configuración de certificados y cifrado apropiada para cada entorno.

Con el perfil HTTP, abre `http://localhost:5000` en el servidor; desde otro dispositivo de la misma LAN, usa `http://<IP-del-servidor>:5000`, siempre que el firewall lo permita.

### Preparación inicial de cuentas

La aplicación no crea el esquema SQL al arrancar ni incluye cuentas con contraseñas predeterminadas. El comando opcional `seed-users` prepara roles y cuentas iniciales sobre una base ya existente; requiere al menos un empleado registrado y solicita contraseñas si no se proporcionaron mediante configuración segura. No reemplaza la creación de tablas ni de los datos de negocio.

```powershell
dotnet run --project .\BodegaPagina\BodegaPagina.csproj -- seed-users
```

Ejecuta este comando únicamente contra la base prevista y después de revisar el entorno. Para restablecer una contraseña se encuentra disponible `reset-password <usuario>`; úsalo de forma controlada y evita poner contraseñas en el historial de comandos.

## Base de datos

No se encontró un archivo `.sql` ni una carpeta de migraciones versionada para crear o poblar el esquema. Consulta [`database/README.md`](database/README.md) antes de preparar una instalación. El inicializador de usuarios no genera tablas. El diagrama incluido es un resumen del modelo, no un sustituto de DDL ni un script ejecutable.

## Documentación

- [Manual de usuario](docs/manual-usuario.md)
- [Diagramas de arquitectura y modelo ER resumido](docs/diagramas-er.md)
- [Guía para agregar capturas](docs/capturas/README.md)
- [Nota sobre disponibilidad del script de base de datos](database/README.md)
- [Licencia MIT](LICENSE)

## Capturas

La carpeta está preparada, pero el repositorio todavía no contiene capturas de la interfaz. Se prevén imágenes del inicio de sesión, el menú, los módulos y una pantalla CRUD; revisa la [guía de capturas](docs/capturas/README.md) para agregarlas.

<!-- Al incorporar los archivos, sustituye este comentario por las imágenes reales:
![Inicio de sesión](docs/capturas/login.png)
![Menú principal](docs/capturas/menu.png)
![Módulos](docs/capturas/modulos.png)
![Administración de registros](docs/capturas/crud-productos.png)
-->

## Licencia

Este proyecto se distribuye bajo la licencia MIT. Revisa el archivo [`LICENSE`](LICENSE).
