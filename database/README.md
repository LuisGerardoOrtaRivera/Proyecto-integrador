# Base de datos

## Estado de los artefactos

En el repositorio actual **no hay un script `.sql`, un respaldo de base de datos ni una carpeta de migraciones versionada**. Por tanto, no existe un archivo que pueda ejecutarse ni un orden de ejecución SQL que documentar. Esta nota deja constancia de la ausencia; no sustituye ni inventa el script faltante.

La aplicación usa Entity Framework Core con SQL Server y un modelo database-first (`BodegaAurreraContext`). Se necesita una instancia ya creada con el esquema y los datos de referencia esperados por las entidades. Sin ese aprovisionamiento externo, el proyecto no es instalable únicamente desde este repositorio.

## Inicialización de cuentas

El inicializador disponible en `BodegaPagina/Data/DbInitializer.cs` ofrece los comandos `seed-users` y `reset-password`. `seed-users` prepara roles y cuentas si hacen falta, y requiere al menos un empleado existente; **no crea la base, tablas, relaciones ni catálogos de negocio**. Úsalo solo después de apuntar a la base correcta y con credenciales iniciales suministradas de forma segura.

Antes de preparar una instalación, configura `ConnectionStrings:Bodega` fuera del repositorio y solicita a la persona responsable de la base el DDL o mecanismo de aprovisionamiento autorizado. No cargues aquí un script hasta verificar su procedencia, compatibilidad y orden de dependencias.

Para un resumen de entidades y relaciones, consulta [`../docs/diagramas-er.md`](../docs/diagramas-er.md); ese diagrama no es DDL.
