# Diagramas de Bodegamax

Este documento resume la arquitectura web y un subconjunto de relaciones del modelo EF Core. Las relaciones se contrastaron con las entidades y navegaciones de `BodegaAurreraContext`; no se muestran las 100 tablas del proyecto.

## Arquitectura de aplicación

```mermaid
flowchart LR
    U[Usuario] --> B[Navegador web]
    B -->|HTTP| MVC[ASP.NET Core MVC<br/>.NET 10]
    MVC --> EF[Entity Framework Core 10<br/>Proveedor SQL Server]
    EF --> DB[(SQL Server)]
```

## Topología de demostración en red local

```mermaid
flowchart LR
    subgraph LAN[Red local de confianza]
        DEV[PC, tableta o teléfono] -->|HTTP :5000| APP
        subgraph SERVER[Computadora servidor]
            APP[Bodegamax<br/>ASP.NET Core MVC]
            SQL[(SQL Server<br/>base ya provisionada)]
            APP -->|Conexión SQL| SQL
        end
    end
```

El perfil HTTP configura el sitio para escuchar en el puerto 5000. Esta topología representa una instalación de demostración; el acceso HTTP debe limitarse a una red confiable. Para una instalación expuesta fuera de la LAN se requiere HTTPS y una revisión de seguridad.

## Modelo entidad-relación resumido

```mermaid
erDiagram
    Marca ||--o{ Producto : identifica
    SubcategoriaProducto ||--o{ Producto : clasifica
    Producto ||--o{ ProductoCategoria : asignacion
    CategoriaProducto ||--o{ ProductoCategoria : agrupa
    Producto ||--o{ PrecioProducto : recibe
    ListaPrecio ||--o{ PrecioProducto : contiene

    Sucursal ||--o{ Almacen : tiene
    Almacen ||--o{ Inventario : registra
    Producto ||--o{ Inventario : existencia
    Almacen ||--o{ MovimientoInventario : origina
    Producto ||--o{ MovimientoInventario : afecta

    Cliente ||--o{ Pedido : solicita
    Sucursal ||--o{ Pedido : atiende
    EstadoPedido ||--o{ Pedido : clasifica
    Pedido ||--o{ DetallePedido : contiene
    Producto ||--o{ DetallePedido : aparece_en

    UsuarioSistema ||--o{ UsuarioRol : asignacion
    RolSistema ||--o{ UsuarioRol : agrupa
    RolSistema ||--o{ RolPermiso : concede
    PermisoSistema ||--o{ RolPermiso : define

    TurnoCaja ||--o{ Venta : registra
```

### Alcance y lectura

- Las relaciones representan navegación y claves foráneas presentes en las clases EF Core, por ejemplo `Almacen.SucursalId`, `Inventario.ProductoId`, `Pedido.EstadoPedidoId` y las entidades puente `ProductoCategoria`, `UsuarioRol` y `RolPermiso`.
- El diagrama no es un ERD completo: omite campos, restricciones, índices, otras entidades y varias relaciones del esquema. Consulta el contexto y las entidades del proyecto para el inventario disponible.
- La presencia de `Venta` y `TurnoCaja` en el modelo refleja datos relacionados; no demuestra que exista un flujo de caja o punto de venta en la interfaz. En esta versión hay CRUD de registros, pero no un proceso de cobro ni de apertura/cierre de turno.
- El repositorio no contiene DDL, migraciones ni script SQL. Por ello, este resumen no debe utilizarse para crear una base de datos ni como sustituto de verificar las restricciones de una instancia real.

Para el alcance funcional y los pasos de instalación, consulta el [README](../README.md) y el [manual de usuario](manual-usuario.md).
