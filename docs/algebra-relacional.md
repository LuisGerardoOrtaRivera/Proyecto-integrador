# Álgebra relacional y consultas SQL equivalentes — Bodegamax

Base de datos `BodegaAurreraProyecto100_Prueba`. Cada ejercicio presenta el enunciado, la expresión en **álgebra relacional** y la **consulta SQL equivalente**. Las consultas usan SQL estándar y son válidas en **SQL Server** y en **PostgreSQL**; se verificaron los nombres de tablas y columnas contra el esquema y la sintaxis de las 22 consultas se ejecutó en un motor SQL de pruebas.

## Notación utilizada

| Símbolo | Operador | Equivalente SQL |
|---|---|---|
| σ | Selección | `WHERE` |
| π | Proyección | `SELECT` (columnas) |
| ρ | Renombrar | `AS` (alias) |
| ⋈ | Reunión (join) | `INNER JOIN … ON` |
| ⟕ | Reunión externa izquierda | `LEFT OUTER JOIN` |
| × | Producto cartesiano | `CROSS JOIN` |
| ∪ , ∩ , − | Unión, intersección, diferencia | `UNION`, `INTERSECT`, `EXCEPT` |
| ÷ | División | doble `NOT EXISTS` |
| γ | Agrupación y agregación | `GROUP BY` + `COUNT/SUM/…`, `HAVING` |
| τ | Ordenamiento | `ORDER BY` |

En γ, la notación es `γ atributos de agrupación ; función(atributo) → alias ( relación )`.

## Parte A. Álgebra relacional básica

### B1. Selección (σ)

**Enunciado.** Mostrar los productos que se encuentran activos.

**Álgebra relacional**

```text
σ Estado = 'Activo' (Producto)
```

**SQL equivalente**

```sql
SELECT *
FROM Producto
WHERE Estado = 'Activo';
```

### B2. Proyección (π)

**Enunciado.** Listar el SKU y el nombre de todos los productos.

**Álgebra relacional**

```text
π SKU, Nombre (Producto)
```

**SQL equivalente**

```sql
SELECT DISTINCT SKU, Nombre
FROM Producto;
```

### B3. Selección + proyección

**Enunciado.** Mostrar folio, fecha y total de las ventas completadas con total mayor a 500.

**Álgebra relacional**

```text
π Folio, FechaHoraVenta, Total ( σ EstadoVenta = 'COMPLETADA' ∧ Total > 500 (Venta) )
```

**SQL equivalente**

```sql
SELECT DISTINCT Folio, FechaHoraVenta, Total
FROM Venta
WHERE EstadoVenta = 'COMPLETADA' AND Total > 500;
```

### B4. Reunión (join) natural/theta

**Enunciado.** Mostrar cada producto con el nombre de su marca.

**Álgebra relacional**

```text
π P.Nombre, M.Nombre ( ρ P (Producto) ⋈ P.MarcaID = M.MarcaID ρ M (Marca) )
```

**SQL equivalente**

```sql
SELECT P.Nombre AS Producto, M.Nombre AS Marca
FROM Producto P
INNER JOIN Marca M ON P.MarcaID = M.MarcaID;
```

### B5. Reunión de tres relaciones

**Enunciado.** Mostrar, por cada venta, los productos vendidos y la cantidad.

**Álgebra relacional**

```text
π V.Folio, P.Nombre, D.Cantidad ( ρ V (Venta) ⋈ V.VentaID = D.VentaID ρ D (DetalleVenta) ⋈ D.ProductoID = P.ProductoID ρ P (Producto) )
```

**SQL equivalente**

```sql
SELECT V.Folio, P.Nombre AS Producto, D.Cantidad
FROM Venta V
INNER JOIN DetalleVenta D ON V.VentaID = D.VentaID
INNER JOIN Producto P ON D.ProductoID = P.ProductoID;
```

### B6. Renombrar (ρ) y auto-reunión

**Enunciado.** Mostrar cada empleado junto al nombre de su jefe directo.

**Álgebra relacional**

```text
π E.Nombres, E.ApellidoPaterno, J.Nombres, J.ApellidoPaterno ( ρ E (Empleado) ⋈ E.JefeEmpleadoID = J.EmpleadoID ρ J (Empleado) )
```

**SQL equivalente**

```sql
SELECT E.Nombres AS Empleado, E.ApellidoPaterno AS ApellidoEmpleado,
       J.Nombres AS Jefe, J.ApellidoPaterno AS ApellidoJefe
FROM Empleado E
INNER JOIN Empleado J ON E.JefeEmpleadoID = J.EmpleadoID;
```

### B7. Unión (∪)

**Enunciado.** Obtener una lista única de nombres y apellido paterno de todas las personas registradas como clientes o como empleados.

**Álgebra relacional**

```text
π Nombres, ApellidoPaterno (Cliente) ∪ π Nombres, ApellidoPaterno (Empleado)
```

**SQL equivalente**

```sql
SELECT Nombres, ApellidoPaterno FROM Cliente
UNION
SELECT Nombres, ApellidoPaterno FROM Empleado;
```

### B8. Diferencia (−)

**Enunciado.** Encontrar los productos que nunca se han vendido.

**Álgebra relacional**

```text
π ProductoID (Producto) − π ProductoID (DetalleVenta)
```

**SQL equivalente**

```sql
SELECT ProductoID FROM Producto
EXCEPT
SELECT ProductoID FROM DetalleVenta;
```

### B9. Intersección (∩)

**Enunciado.** Encontrar los productos que tienen existencias en inventario y que además cuentan con un proveedor registrado.

**Álgebra relacional**

```text
π ProductoID (Inventario) ∩ π ProductoID (ProductoProveedor)
```

**SQL equivalente**

```sql
SELECT ProductoID FROM Inventario
INTERSECT
SELECT ProductoID FROM ProductoProveedor;
```

### B10. Producto cartesiano (×)

**Enunciado.** Generar todas las combinaciones posibles de sucursal y método de pago (por ejemplo, para configurar qué métodos acepta cada sucursal).

**Álgebra relacional**

```text
π S.Nombre, M.Nombre ( ρ S (Sucursal) × ρ M (MetodoPago) )
```

**SQL equivalente**

```sql
SELECT S.Nombre AS Sucursal, M.Nombre AS MetodoPago
FROM Sucursal S
CROSS JOIN MetodoPago M;
```

## Parte B. Álgebra relacional extendida

### E1. Agregación y agrupación (γ)

**Enunciado.** Obtener, por cliente, el número de ventas completadas y el monto total comprado.

**Álgebra relacional**

```text
γ ClienteID ; COUNT(*) → NumVentas, SUM(Total) → TotalComprado ( σ EstadoVenta = 'COMPLETADA' (Venta) )
```

**SQL equivalente**

```sql
SELECT ClienteID, COUNT(*) AS NumVentas, SUM(Total) AS TotalComprado
FROM Venta
WHERE EstadoVenta = 'COMPLETADA'
GROUP BY ClienteID;
```

### E2. Agregación sobre una reunión

**Enunciado.** Calcular la existencia total de cada producto sumando todos los almacenes.

**Álgebra relacional**

```text
γ P.ProductoID, P.Nombre ; SUM(I.Existencia) → ExistenciaTotal ( ρ P (Producto) ⋈ P.ProductoID = I.ProductoID ρ I (Inventario) )
```

**SQL equivalente**

```sql
SELECT P.ProductoID, P.Nombre, SUM(I.Existencia) AS ExistenciaTotal
FROM Producto P
INNER JOIN Inventario I ON P.ProductoID = I.ProductoID
GROUP BY P.ProductoID, P.Nombre;
```

### E3. Agrupación con condición sobre el grupo (HAVING)

**Enunciado.** Listar las marcas que tienen más de un producto registrado.

**Álgebra relacional**

```text
σ NumProductos > 1 ( γ MarcaID ; COUNT(*) → NumProductos (Producto) )
```

**SQL equivalente**

```sql
SELECT MarcaID, COUNT(*) AS NumProductos
FROM Producto
GROUP BY MarcaID
HAVING COUNT(*) > 1;
```

### E4. Agregación sobre cuatro relaciones

**Enunciado.** Calcular el total vendido por sucursal (ventas completadas).

**Álgebra relacional**

```text
γ S.Nombre ; SUM(V.Total) → TotalVendido ( σ V.EstadoVenta = 'COMPLETADA' ( ρ V (Venta) ⋈ V.TurnoCajaID = T.TurnoCajaID ρ T (TurnoCaja) ⋈ T.CajaID = C.CajaID ρ C (Caja) ⋈ C.SucursalID = S.SucursalID ρ S (Sucursal) ) )
```

**SQL equivalente**

```sql
SELECT S.Nombre AS Sucursal, SUM(V.Total) AS TotalVendido
FROM Venta V
INNER JOIN TurnoCaja T ON V.TurnoCajaID = T.TurnoCajaID
INNER JOIN Caja C ON T.CajaID = C.CajaID
INNER JOIN Sucursal S ON C.SucursalID = S.SucursalID
WHERE V.EstadoVenta = 'COMPLETADA'
GROUP BY S.Nombre;
```

### E5. Reunión externa izquierda (⟕)

**Enunciado.** Mostrar todos los productos con su existencia, incluyendo los que no tienen registro en inventario.

**Álgebra relacional**

```text
π P.Nombre, I.AlmacenID, I.Existencia ( ρ P (Producto) ⟕ P.ProductoID = I.ProductoID ρ I (Inventario) )
```

**SQL equivalente**

```sql
SELECT P.Nombre, I.AlmacenID, I.Existencia
FROM Producto P
LEFT OUTER JOIN Inventario I ON P.ProductoID = I.ProductoID;
```

### E6. Reunión externa + agregación

**Enunciado.** Mostrar todos los clientes con su número de ventas, incluyendo los que aún no han comprado (cero ventas).

**Álgebra relacional**

```text
γ C.ClienteID, C.Nombres ; COUNT(V.VentaID) → NumVentas ( ρ C (Cliente) ⟕ C.ClienteID = V.ClienteID ρ V (Venta) )
```

**SQL equivalente**

```sql
SELECT C.ClienteID, C.Nombres, COUNT(V.VentaID) AS NumVentas
FROM Cliente C
LEFT OUTER JOIN Venta V ON C.ClienteID = V.ClienteID
GROUP BY C.ClienteID, C.Nombres;
```

### E7. División (÷)

**Enunciado.** Encontrar los clientes que han comprado todos los productos de la marca con MarcaID = 1.

**Álgebra relacional**

```text
π ClienteID, ProductoID ( ρ V (Venta) ⋈ V.VentaID = D.VentaID ρ D (DetalleVenta) ) ÷ π ProductoID ( σ MarcaID = 1 (Producto) )
```

**SQL equivalente**

```sql
-- La división se expresa con doble NOT EXISTS
SELECT DISTINCT V.ClienteID
FROM Venta V
WHERE V.ClienteID IS NOT NULL
  AND NOT EXISTS (
      SELECT P.ProductoID
      FROM Producto P
      WHERE P.MarcaID = 1
        AND NOT EXISTS (
            SELECT 1
            FROM Venta V2
            INNER JOIN DetalleVenta D ON V2.VentaID = D.VentaID
            WHERE V2.ClienteID = V.ClienteID
              AND D.ProductoID = P.ProductoID));
```

### E8. Reunión de tres relaciones con selección

**Enunciado.** Listar los usuarios con sus roles vigentes (activos y sin fecha de fin).

**Álgebra relacional**

```text
π U.NombreUsuario, R.NombreRol ( σ UR.Activo = 1 ∧ UR.FechaFin = NULL ( ρ U (UsuarioSistema) ⋈ U.UsuarioSistemaID = UR.UsuarioSistemaID ρ UR (UsuarioRol) ⋈ UR.RolSistemaID = R.RolSistemaID ρ R (RolSistema) ) )
```

**SQL equivalente**

```sql
SELECT U.NombreUsuario, R.NombreRol
FROM UsuarioSistema U
INNER JOIN UsuarioRol UR ON U.UsuarioSistemaID = UR.UsuarioSistemaID
INNER JOIN RolSistema R ON UR.RolSistemaID = R.RolSistemaID
WHERE UR.Activo = 1 AND UR.FechaFin IS NULL;
```

### E9. Condición entre atributos de la misma tupla

**Enunciado.** Mostrar los productos cuya existencia es menor o igual a su punto de reorden en cada almacén (necesitan reposición).

**Álgebra relacional**

```text
π P.Nombre, A.Nombre, I.Existencia, I.PuntoReorden ( σ I.Existencia ≤ I.PuntoReorden ( ρ I (Inventario) ⋈ I.ProductoID = P.ProductoID ρ P (Producto) ⋈ I.AlmacenID = A.AlmacenID ρ A (Almacen) ) )
```

**SQL equivalente**

```sql
SELECT P.Nombre AS Producto, A.Nombre AS Almacen, I.Existencia, I.PuntoReorden
FROM Inventario I
INNER JOIN Producto P ON I.ProductoID = P.ProductoID
INNER JOIN Almacen A ON I.AlmacenID = A.AlmacenID
WHERE I.Existencia <= I.PuntoReorden;
```

### E10. Agregación sobre pagos

**Enunciado.** Calcular el importe total cobrado por método de pago (pagos aplicados).

**Álgebra relacional**

```text
γ M.Nombre ; SUM(P.Importe) → TotalCobrado ( σ P.EstadoPago = 'APLICADO' ( ρ P (PagoVenta) ⋈ P.MetodoPagoID = M.MetodoPagoID ρ M (MetodoPago) ) )
```

**SQL equivalente**

```sql
SELECT M.Nombre AS MetodoPago, SUM(P.Importe) AS TotalCobrado
FROM PagoVenta P
INNER JOIN MetodoPago M ON P.MetodoPagoID = M.MetodoPagoID
WHERE P.EstadoPago = 'APLICADO'
GROUP BY M.Nombre;
```

### E11. Ordenamiento (τ) y proyección

**Enunciado.** Mostrar las ventas completadas ordenadas de la de mayor a la de menor total.

**Álgebra relacional**

```text
τ Total ↓ ( π Folio, FechaHoraVenta, Total ( σ EstadoVenta = 'COMPLETADA' (Venta) ) )
```

**SQL equivalente**

```sql
SELECT Folio, FechaHoraVenta, Total
FROM Venta
WHERE EstadoVenta = 'COMPLETADA'
ORDER BY Total DESC;
```

### E12. Jerarquía (auto-reunión) con agregación

**Enunciado.** Contar cuántos subordinados directos tiene cada jefe.

**Álgebra relacional**

```text
γ J.EmpleadoID, J.Nombres ; COUNT(E.EmpleadoID) → Subordinados ( ρ J (Empleado) ⋈ J.EmpleadoID = E.JefeEmpleadoID ρ E (Empleado) )
```

**SQL equivalente**

```sql
SELECT J.EmpleadoID, J.Nombres, COUNT(E.EmpleadoID) AS Subordinados
FROM Empleado J
INNER JOIN Empleado E ON J.EmpleadoID = E.JefeEmpleadoID
GROUP BY J.EmpleadoID, J.Nombres;
```

## Nota sobre diferencias entre motores

Las 22 consultas no usan funciones propietarias, por lo que no requieren cambios entre SQL Server y PostgreSQL. Si se agregan límites de filas, SQL Server usa `TOP n` y PostgreSQL usa `LIMIT n`.
