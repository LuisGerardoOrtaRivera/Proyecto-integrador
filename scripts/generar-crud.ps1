<#
.SYNOPSIS
    Genera 1 controlador y 5 vistas (Index, Details, Create, Edit, Delete) por cada una
    de las 93 tablas de llave primaria simple usando dotnet aspnet-codegenerator y las
    plantillas personalizadas de BodegaPagina/Templates/.
#>
param(
    [string]$SoloModelo = ""
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$projectDir = Join-Path $repoRoot "BodegaPagina"

# Lista exacta de las 93 tablas con llave primaria simple (las 7 compuestas se gestionan en su entidad padre)
$tablas = @(
    @{ Modelo = "Empresa"; Controlador = "EmpresasController" },
    @{ Modelo = "TipoSucursal"; Controlador = "TipoSucursalesController" },
    @{ Modelo = "Sucursal"; Controlador = "SucursalesController" },
    @{ Modelo = "Region"; Controlador = "RegionesController" },
    @{ Modelo = "ZonaOperativa"; Controlador = "ZonaOperativasController" },
    @{ Modelo = "Departamento"; Controlador = "DepartamentosController" },
    @{ Modelo = "Puesto"; Controlador = "PuestosController" },
    @{ Modelo = "Empleado"; Controlador = "EmpleadosController" },
    @{ Modelo = "Pais"; Controlador = "PaisesController" },
    @{ Modelo = "Estado"; Controlador = "EstadosController" },
    @{ Modelo = "Municipio"; Controlador = "MunicipiosController" },
    @{ Modelo = "CodigoPostal"; Controlador = "CodigosPostalesController" },
    @{ Modelo = "Colonia"; Controlador = "ColoniasController" },
    @{ Modelo = "TipoDireccion"; Controlador = "TiposDireccionController" },
    @{ Modelo = "Direccion"; Controlador = "DireccionesController" },
    @{ Modelo = "ClienteDireccion"; Controlador = "ClienteDireccionesController" },
    @{ Modelo = "EmpleadoDireccion"; Controlador = "EmpleadoDireccionesController" },
    @{ Modelo = "ZonaEntrega"; Controlador = "ZonasEntregaController" },
    @{ Modelo = "TipoCliente"; Controlador = "TiposClienteController" },
    @{ Modelo = "Cliente"; Controlador = "ClientesController" },
    @{ Modelo = "ClienteTelefono"; Controlador = "ClienteTelefonosController" },
    @{ Modelo = "ClienteCorreo"; Controlador = "ClienteCorreosController" },
    @{ Modelo = "ProgramaLealtad"; Controlador = "ProgramasLealtadController" },
    @{ Modelo = "NivelLealtad"; Controlador = "NivelesLealtadController" },
    @{ Modelo = "ClienteProgramaLealtad"; Controlador = "ClienteProgramasLealtadController" },
    @{ Modelo = "MovimientoPuntos"; Controlador = "MovimientosPuntosController" },
    @{ Modelo = "ClienteCupon"; Controlador = "ClienteCuponesController" },
    @{ Modelo = "CategoriaProducto"; Controlador = "CategoriasProductoController" },
    @{ Modelo = "SubcategoriaProducto"; Controlador = "SubcategoriasProductoController" },
    @{ Modelo = "Marca"; Controlador = "MarcasController" },
    @{ Modelo = "UnidadMedida"; Controlador = "UnidadesMedidaController" },
    @{ Modelo = "Producto"; Controlador = "ProductosController" },
    @{ Modelo = "CodigoBarrasProducto"; Controlador = "CodigosBarrasProductoController" },
    @{ Modelo = "PresentacionProducto"; Controlador = "PresentacionesProductoController" },
    @{ Modelo = "Impuesto"; Controlador = "ImpuestosController" },
    @{ Modelo = "ListaPrecio"; Controlador = "ListasPrecioController" },
    @{ Modelo = "PrecioProducto"; Controlador = "PreciosProductoController" },
    @{ Modelo = "HistorialPrecio"; Controlador = "HistorialPreciosController" },
    @{ Modelo = "Proveedor"; Controlador = "ProveedoresController" },
    @{ Modelo = "ContactoProveedor"; Controlador = "ContactosProveedorController" },
    @{ Modelo = "ProductoProveedor"; Controlador = "ProductosProveedorController" },
    @{ Modelo = "OrdenCompra"; Controlador = "OrdenesCompraController" },
    @{ Modelo = "DetalleOrdenCompra"; Controlador = "DetallesOrdenCompraController" },
    @{ Modelo = "RecepcionCompra"; Controlador = "RecepcionesCompraController" },
    @{ Modelo = "DetalleRecepcion"; Controlador = "DetallesRecepcionController" },
    @{ Modelo = "TipoAlmacen"; Controlador = "TiposAlmacenController" },
    @{ Modelo = "Almacen"; Controlador = "AlmacenesController" },
    @{ Modelo = "Inventario"; Controlador = "InventariosController" },
    @{ Modelo = "MovimientoInventario"; Controlador = "MovimientosInventarioController" },
    @{ Modelo = "ConteoInventario"; Controlador = "ConteosInventarioController" },
    @{ Modelo = "SolicitudReabastecimiento"; Controlador = "SolicitudesReabastecimientoController" },
    @{ Modelo = "DetalleSolicitudReabastecimiento"; Controlador = "DetallesSolicitudReabastecimientoController" },
    @{ Modelo = "Caja"; Controlador = "CajasController" },
    @{ Modelo = "TerminalPago"; Controlador = "TerminalesPagoController" },
    @{ Modelo = "TurnoCaja"; Controlador = "TurnosCajaCrudController" },
    @{ Modelo = "MetodoPago"; Controlador = "MetodosPagoController" },
    @{ Modelo = "Venta"; Controlador = "VentasController" },
    @{ Modelo = "DetalleVenta"; Controlador = "DetallesVentaController" },
    @{ Modelo = "PagoVenta"; Controlador = "PagosVentaController" },
    @{ Modelo = "Factura"; Controlador = "FacturasController" },
    @{ Modelo = "CampanaPromocional"; Controlador = "CampanasPromocionalesController" },
    @{ Modelo = "CampanaProducto"; Controlador = "CampanaProductosController" },
    @{ Modelo = "ReglaDescuento"; Controlador = "ReglasDescuentoController" },
    @{ Modelo = "Promocion"; Controlador = "PromocionesController" },
    @{ Modelo = "PromocionReglaDescuento"; Controlador = "PromocionesReglaDescuentoController" },
    @{ Modelo = "Cupon"; Controlador = "CuponesController" },
    @{ Modelo = "EstadoPedido"; Controlador = "EstadosPedidoController" },
    @{ Modelo = "Pedido"; Controlador = "PedidosController" },
    @{ Modelo = "DetallePedido"; Controlador = "DetallesPedidoController" },
    @{ Modelo = "HistorialEstadoPedido"; Controlador = "HistorialEstadosPedidoController" },
    @{ Modelo = "Entrega"; Controlador = "EntregasController" },
    @{ Modelo = "TipoVehiculo"; Controlador = "TiposVehiculoController" },
    @{ Modelo = "Vehiculo"; Controlador = "VehiculosController" },
    @{ Modelo = "Repartidor"; Controlador = "RepartidoresController" },
    @{ Modelo = "RutaEntrega"; Controlador = "RutasEntregaController" },
    @{ Modelo = "ParadaRuta"; Controlador = "ParadasRutaController" },
    @{ Modelo = "SeguimientoEntrega"; Controlador = "SeguimientosEntregaController" },
    @{ Modelo = "TipoDevolucion"; Controlador = "TiposDevolucionController" },
    @{ Modelo = "MotivoDevolucion"; Controlador = "MotivosDevolucionController" },
    @{ Modelo = "EstadoDevolucion"; Controlador = "EstadosDevolucionController" },
    @{ Modelo = "MetodoReembolso"; Controlador = "MetodosReembolsoController" },
    @{ Modelo = "Devolucion"; Controlador = "DevolucionesController" },
    @{ Modelo = "DetalleDevolucion"; Controlador = "DetallesDevolucionController" },
    @{ Modelo = "InspeccionDevolucion"; Controlador = "InspeccionesDevolucionController" },
    @{ Modelo = "AutorizacionDevolucion"; Controlador = "AutorizacionesDevolucionController" },
    @{ Modelo = "Reembolso"; Controlador = "ReembolsosController" },
    @{ Modelo = "AjusteInventarioDevolucion"; Controlador = "AjustesInventarioDevolucionController" },
    @{ Modelo = "UsuarioSistema"; Controlador = "UsuariosSistemaController" },
    @{ Modelo = "RolSistema"; Controlador = "RolesSistemaController" },
    @{ Modelo = "PermisoSistema"; Controlador = "PermisosSistemaController" },
    @{ Modelo = "BitacoraAuditoria"; Controlador = "BitacorasAuditoriaController" },
    @{ Modelo = "TipoIncidencia"; Controlador = "TiposIncidenciaController" },
    @{ Modelo = "Incidencia"; Controlador = "IncidenciasController" }
)

if (-not [string]::IsNullOrWhiteSpace($SoloModelo)) {
    $tablas = @($tablas | Where-Object { $_.Modelo -eq $SoloModelo })
    if ($tablas.Count -eq 0) {
        throw "No se encontró el modelo '$SoloModelo' en la lista de 93 tablas."
    }
}

Write-Host "Compilando proyecto base antes de generar CRUDs..." -ForegroundColor Cyan
Push-Location $repoRoot
try {
    dotnet tool restore | Out-Null
    dotnet build BodegaPagina/BodegaPagina.csproj --no-restore
    if ($LASTEXITCODE -ne 0) { throw "Error de compilación previo a la generación." }
}
finally {
    Pop-Location
}

$total = $tablas.Count
$indice = 0

Push-Location $projectDir
try {
    foreach ($item in $tablas) {
        $indice++
        $modelo = $item.Modelo
        $ctrl = $item.Controlador
        Write-Host ("[{0}/{1}] Generando {2} ({3})..." -f $indice, $total, $ctrl, $modelo) -ForegroundColor Yellow

        $salida = dotnet tool run dotnet-aspnet-codegenerator controller `
            -name $ctrl `
            -m $modelo `
            -dc BodegaAurreraContext `
            --relativeFolderPath Controllers/Crud `
            -udl `
            --referenceScriptLibraries `
            --no-build `
            -f 2>&1

        $salida | ForEach-Object { Write-Host $_ }
        if ($LASTEXITCODE -ne 0 -or ($salida -join "`n") -match "There was an error running the template") {
            throw "Falló dotnet-aspnet-codegenerator para $modelo ($ctrl)."
        }
    }
}
finally {
    Pop-Location
}

Write-Host "Generación completada correctamente: $total controladores y $($total * 5) vistas." -ForegroundColor Green
