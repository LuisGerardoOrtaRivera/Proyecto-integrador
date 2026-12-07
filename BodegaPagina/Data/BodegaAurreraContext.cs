using System;
using System.Collections.Generic;
using BodegaPagina.Models;
using Microsoft.EntityFrameworkCore;

namespace BodegaPagina.Data;

public partial class BodegaAurreraContext : DbContext
{
    public BodegaAurreraContext(DbContextOptions<BodegaAurreraContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AjusteInventarioDevolucion> AjusteInventarioDevolucion { get; set; }

    public virtual DbSet<Almacen> Almacen { get; set; }

    public virtual DbSet<AutorizacionDevolucion> AutorizacionDevolucion { get; set; }

    public virtual DbSet<BitacoraAuditoria> BitacoraAuditoria { get; set; }

    public virtual DbSet<Caja> Caja { get; set; }

    public virtual DbSet<CampanaProducto> CampanaProducto { get; set; }

    public virtual DbSet<CampanaPromocional> CampanaPromocional { get; set; }

    public virtual DbSet<CategoriaProducto> CategoriaProducto { get; set; }

    public virtual DbSet<Cliente> Cliente { get; set; }

    public virtual DbSet<ClienteCorreo> ClienteCorreo { get; set; }

    public virtual DbSet<ClienteCupon> ClienteCupon { get; set; }

    public virtual DbSet<ClienteDireccion> ClienteDireccion { get; set; }

    public virtual DbSet<ClienteProgramaLealtad> ClienteProgramaLealtad { get; set; }

    public virtual DbSet<ClienteTelefono> ClienteTelefono { get; set; }

    public virtual DbSet<CodigoBarrasProducto> CodigoBarrasProducto { get; set; }

    public virtual DbSet<CodigoPostal> CodigoPostal { get; set; }

    public virtual DbSet<Colonia> Colonia { get; set; }

    public virtual DbSet<ContactoProveedor> ContactoProveedor { get; set; }

    public virtual DbSet<ConteoInventario> ConteoInventario { get; set; }

    public virtual DbSet<Cupon> Cupon { get; set; }

    public virtual DbSet<Departamento> Departamento { get; set; }

    public virtual DbSet<DetalleDevolucion> DetalleDevolucion { get; set; }

    public virtual DbSet<DetalleOrdenCompra> DetalleOrdenCompra { get; set; }

    public virtual DbSet<DetallePedido> DetallePedido { get; set; }

    public virtual DbSet<DetalleRecepcion> DetalleRecepcion { get; set; }

    public virtual DbSet<DetalleSolicitudReabastecimiento> DetalleSolicitudReabastecimiento { get; set; }

    public virtual DbSet<DetalleVenta> DetalleVenta { get; set; }

    public virtual DbSet<Devolucion> Devolucion { get; set; }

    public virtual DbSet<Direccion> Direccion { get; set; }

    public virtual DbSet<Empleado> Empleado { get; set; }

    public virtual DbSet<EmpleadoDepartamento> EmpleadoDepartamento { get; set; }

    public virtual DbSet<EmpleadoDireccion> EmpleadoDireccion { get; set; }

    public virtual DbSet<EmpleadoSucursal> EmpleadoSucursal { get; set; }

    public virtual DbSet<Empresa> Empresa { get; set; }

    public virtual DbSet<Entrega> Entrega { get; set; }

    public virtual DbSet<Estado> Estado { get; set; }

    public virtual DbSet<EstadoDevolucion> EstadoDevolucion { get; set; }

    public virtual DbSet<EstadoPedido> EstadoPedido { get; set; }

    public virtual DbSet<Factura> Factura { get; set; }

    public virtual DbSet<HistorialEstadoPedido> HistorialEstadoPedido { get; set; }

    public virtual DbSet<HistorialPrecio> HistorialPrecio { get; set; }

    public virtual DbSet<Impuesto> Impuesto { get; set; }

    public virtual DbSet<Incidencia> Incidencia { get; set; }

    public virtual DbSet<InspeccionDevolucion> InspeccionDevolucion { get; set; }

    public virtual DbSet<Inventario> Inventario { get; set; }

    public virtual DbSet<ListaPrecio> ListaPrecio { get; set; }

    public virtual DbSet<Marca> Marca { get; set; }

    public virtual DbSet<MetodoPago> MetodoPago { get; set; }

    public virtual DbSet<MetodoReembolso> MetodoReembolso { get; set; }

    public virtual DbSet<MotivoDevolucion> MotivoDevolucion { get; set; }

    public virtual DbSet<MovimientoInventario> MovimientoInventario { get; set; }

    public virtual DbSet<MovimientoPuntos> MovimientoPuntos { get; set; }

    public virtual DbSet<Municipio> Municipio { get; set; }

    public virtual DbSet<NivelLealtad> NivelLealtad { get; set; }

    public virtual DbSet<OrdenCompra> OrdenCompra { get; set; }

    public virtual DbSet<PagoVenta> PagoVenta { get; set; }

    public virtual DbSet<Pais> Pais { get; set; }

    public virtual DbSet<ParadaRuta> ParadaRuta { get; set; }

    public virtual DbSet<Pedido> Pedido { get; set; }

    public virtual DbSet<PermisoSistema> PermisoSistema { get; set; }

    public virtual DbSet<PrecioProducto> PrecioProducto { get; set; }

    public virtual DbSet<PresentacionProducto> PresentacionProducto { get; set; }

    public virtual DbSet<Producto> Producto { get; set; }

    public virtual DbSet<ProductoCategoria> ProductoCategoria { get; set; }

    public virtual DbSet<ProductoImpuesto> ProductoImpuesto { get; set; }

    public virtual DbSet<ProductoPromocion> ProductoPromocion { get; set; }

    public virtual DbSet<ProductoProveedor> ProductoProveedor { get; set; }

    public virtual DbSet<ProgramaLealtad> ProgramaLealtad { get; set; }

    public virtual DbSet<Promocion> Promocion { get; set; }

    public virtual DbSet<PromocionReglaDescuento> PromocionReglaDescuento { get; set; }

    public virtual DbSet<Proveedor> Proveedor { get; set; }

    public virtual DbSet<Puesto> Puesto { get; set; }

    public virtual DbSet<RecepcionCompra> RecepcionCompra { get; set; }

    public virtual DbSet<Reembolso> Reembolso { get; set; }

    public virtual DbSet<Region> Region { get; set; }

    public virtual DbSet<ReglaDescuento> ReglaDescuento { get; set; }

    public virtual DbSet<Repartidor> Repartidor { get; set; }

    public virtual DbSet<RolPermiso> RolPermiso { get; set; }

    public virtual DbSet<RolSistema> RolSistema { get; set; }

    public virtual DbSet<RutaEntrega> RutaEntrega { get; set; }

    public virtual DbSet<SeguimientoEntrega> SeguimientoEntrega { get; set; }

    public virtual DbSet<SolicitudReabastecimiento> SolicitudReabastecimiento { get; set; }

    public virtual DbSet<SubcategoriaProducto> SubcategoriaProducto { get; set; }

    public virtual DbSet<Sucursal> Sucursal { get; set; }

    public virtual DbSet<TerminalPago> TerminalPago { get; set; }

    public virtual DbSet<TipoAlmacen> TipoAlmacen { get; set; }

    public virtual DbSet<TipoCliente> TipoCliente { get; set; }

    public virtual DbSet<TipoDevolucion> TipoDevolucion { get; set; }

    public virtual DbSet<TipoDireccion> TipoDireccion { get; set; }

    public virtual DbSet<TipoIncidencia> TipoIncidencia { get; set; }

    public virtual DbSet<TipoSucursal> TipoSucursal { get; set; }

    public virtual DbSet<TipoVehiculo> TipoVehiculo { get; set; }

    public virtual DbSet<TurnoCaja> TurnoCaja { get; set; }

    public virtual DbSet<UnidadMedida> UnidadMedida { get; set; }

    public virtual DbSet<UsuarioRol> UsuarioRol { get; set; }

    public virtual DbSet<UsuarioSistema> UsuarioSistema { get; set; }

    public virtual DbSet<Vehiculo> Vehiculo { get; set; }

    public virtual DbSet<Venta> Venta { get; set; }

    public virtual DbSet<ZonaEntrega> ZonaEntrega { get; set; }

    public virtual DbSet<ZonaOperativa> ZonaOperativa { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AjusteInventarioDevolucion>(entity =>
        {
            entity.Property(e => e.AjusteInventarioDevolucionId).HasColumnName("AjusteInventarioDevolucionID");
            entity.Property(e => e.AlmacenId).HasColumnName("AlmacenID");
            entity.Property(e => e.Cantidad).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CostoUnitario).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.DetalleDevolucionId).HasColumnName("DetalleDevolucionID");
            entity.Property(e => e.FechaAjuste)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_AjusteInventarioDevolucion_Fecha");
            entity.Property(e => e.MovimientoInventarioId).HasColumnName("MovimientoInventarioID");
            entity.Property(e => e.Observaciones).HasMaxLength(300);
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.TipoAjuste).HasMaxLength(20);

            entity.HasOne(d => d.Almacen).WithMany(p => p.AjusteInventarioDevolucion)
                .HasForeignKey(d => d.AlmacenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AjusteInventarioDevolucion_Almacen");

            entity.HasOne(d => d.DetalleDevolucion).WithMany(p => p.AjusteInventarioDevolucion)
                .HasForeignKey(d => d.DetalleDevolucionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AjusteInventarioDevolucion_DetalleDevolucion");

            entity.HasOne(d => d.MovimientoInventario).WithMany(p => p.AjusteInventarioDevolucion)
                .HasForeignKey(d => d.MovimientoInventarioId)
                .HasConstraintName("FK_AjusteInventarioDevolucion_MovimientoInventario");

            entity.HasOne(d => d.Producto).WithMany(p => p.AjusteInventarioDevolucion)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AjusteInventarioDevolucion_Producto");
        });

        modelBuilder.Entity<Almacen>(entity =>
        {
            entity.HasIndex(e => new { e.SucursalId, e.CodigoAlmacen }, "UQ_Almacen_SucursalCodigo").IsUnique();

            entity.Property(e => e.AlmacenId).HasColumnName("AlmacenID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Almacen_Activo");
            entity.Property(e => e.CodigoAlmacen).HasMaxLength(30);
            entity.Property(e => e.FechaAlta)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Almacen_FechaAlta");
            entity.Property(e => e.Nombre).HasMaxLength(120);
            entity.Property(e => e.SucursalId).HasColumnName("SucursalID");
            entity.Property(e => e.TipoAlmacenId).HasColumnName("TipoAlmacenID");
            entity.Property(e => e.Ubicacion).HasMaxLength(200);

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Almacen)
                .HasForeignKey(d => d.SucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Almacen_Sucursal");

            entity.HasOne(d => d.TipoAlmacen).WithMany(p => p.Almacen)
                .HasForeignKey(d => d.TipoAlmacenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Almacen_TipoAlmacen");
        });

        modelBuilder.Entity<AutorizacionDevolucion>(entity =>
        {
            entity.Property(e => e.AutorizacionDevolucionId).HasColumnName("AutorizacionDevolucionID");
            entity.Property(e => e.Comentario).HasMaxLength(500);
            entity.Property(e => e.Decision).HasMaxLength(20);
            entity.Property(e => e.DevolucionId).HasColumnName("DevolucionID");
            entity.Property(e => e.EmpleadoId).HasColumnName("EmpleadoID");
            entity.Property(e => e.FechaDecision)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_AutorizacionDevolucion_Fecha");
            entity.Property(e => e.ImporteMaximoAutorizado).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.Devolucion).WithMany(p => p.AutorizacionDevolucion)
                .HasForeignKey(d => d.DevolucionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AutorizacionDevolucion_Devolucion");

            entity.HasOne(d => d.Empleado).WithMany(p => p.AutorizacionDevolucion)
                .HasForeignKey(d => d.EmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AutorizacionDevolucion_Empleado");
        });

        modelBuilder.Entity<BitacoraAuditoria>(entity =>
        {
            entity.Property(e => e.BitacoraAuditoriaId).HasColumnName("BitacoraAuditoriaID");
            entity.Property(e => e.AgenteUsuario).HasMaxLength(512);
            entity.Property(e => e.DireccionIp)
                .HasMaxLength(45)
                .HasColumnName("DireccionIP");
            entity.Property(e => e.FechaEvento)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_BitacoraAuditoria_FechaEvento");
            entity.Property(e => e.RegistroId).HasColumnName("RegistroID");
            entity.Property(e => e.Resultado)
                .HasMaxLength(20)
                .HasDefaultValue("Exito", "DF_BitacoraAuditoria_Resultado");
            entity.Property(e => e.TablaAfectada).HasMaxLength(128);
            entity.Property(e => e.TipoEvento).HasMaxLength(30);
            entity.Property(e => e.UsuarioSistemaId).HasColumnName("UsuarioSistemaID");

            entity.HasOne(d => d.UsuarioSistema).WithMany(p => p.BitacoraAuditoria)
                .HasForeignKey(d => d.UsuarioSistemaId)
                .HasConstraintName("FK_BitacoraAuditoria_UsuarioSistema");
        });

        modelBuilder.Entity<Caja>(entity =>
        {
            entity.HasIndex(e => new { e.SucursalId, e.NumeroCaja }, "UQ_Caja_Sucursal_Numero").IsUnique();

            entity.Property(e => e.CajaId).HasColumnName("CajaID");
            entity.Property(e => e.Descripcion).HasMaxLength(100);
            entity.Property(e => e.EstadoCaja)
                .HasMaxLength(20)
                .HasDefaultValue("ACTIVA", "DF_Caja_EstadoCaja");
            entity.Property(e => e.FechaAlta)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Caja_FechaAlta");
            entity.Property(e => e.FechaBaja).HasPrecision(0);
            entity.Property(e => e.NumeroCaja).HasMaxLength(20);
            entity.Property(e => e.SucursalId).HasColumnName("SucursalID");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Caja)
                .HasForeignKey(d => d.SucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Caja_Sucursal");
        });

        modelBuilder.Entity<CampanaProducto>(entity =>
        {
            entity.HasIndex(e => new { e.CampanaPromocionalId, e.ProductoId, e.PromocionId }, "UQ_CampanaProducto_CampanaProductoPromocion").IsUnique();

            entity.Property(e => e.CampanaProductoId).HasColumnName("CampanaProductoID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_CampanaProducto_Activo");
            entity.Property(e => e.CampanaPromocionalId).HasColumnName("CampanaPromocionalID");
            entity.Property(e => e.DescuentoPorcentaje).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.LimiteUnidades).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.PrecioOferta).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.PromocionId).HasColumnName("PromocionID");

            entity.HasOne(d => d.CampanaPromocional).WithMany(p => p.CampanaProducto)
                .HasForeignKey(d => d.CampanaPromocionalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CampanaProducto_CampanaPromocional");

            entity.HasOne(d => d.Producto).WithMany(p => p.CampanaProducto)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CampanaProducto_Producto");

            entity.HasOne(d => d.Promocion).WithMany(p => p.CampanaProducto)
                .HasForeignKey(d => d.PromocionId)
                .HasConstraintName("FK_CampanaProducto_Promocion");
        });

        modelBuilder.Entity<CampanaPromocional>(entity =>
        {
            entity.HasIndex(e => e.CodigoCampana, "UQ_CampanaPromocional_Codigo").IsUnique();

            entity.Property(e => e.CampanaPromocionalId).HasColumnName("CampanaPromocionalID");
            entity.Property(e => e.CodigoCampana).HasMaxLength(30);
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("BORRADOR", "DF_CampanaPromocional_Estado");
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_CampanaPromocional_FechaCreacion");
            entity.Property(e => e.FechaFin).HasPrecision(0);
            entity.Property(e => e.FechaInicio).HasPrecision(0);
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.Presupuesto).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.UsuarioSistemaId).HasColumnName("UsuarioSistemaID");

            entity.HasOne(d => d.UsuarioSistema).WithMany(p => p.CampanaPromocional)
                .HasForeignKey(d => d.UsuarioSistemaId)
                .HasConstraintName("FK_CampanaPromocional_UsuarioSistema");
        });

        modelBuilder.Entity<CategoriaProducto>(entity =>
        {
            entity.HasIndex(e => e.CodigoCategoria, "UQ_CategoriaProducto_Codigo").IsUnique();

            entity.Property(e => e.CategoriaProductoId).HasColumnName("CategoriaProductoID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_CategoriaProducto_Activo");
            entity.Property(e => e.CategoriaPadreId).HasColumnName("CategoriaPadreID");
            entity.Property(e => e.CodigoCategoria).HasMaxLength(30);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Nombre).HasMaxLength(120);

            entity.HasOne(d => d.CategoriaPadre).WithMany(p => p.InverseCategoriaPadre)
                .HasForeignKey(d => d.CategoriaPadreId)
                .HasConstraintName("FK_CategoriaProducto_CategoriaPadre");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasIndex(e => e.CodigoCliente, "UQ_Cliente_CodigoCliente").IsUnique();

            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.ApellidoMaterno).HasMaxLength(80);
            entity.Property(e => e.ApellidoPaterno).HasMaxLength(80);
            entity.Property(e => e.CodigoCliente).HasMaxLength(30);
            entity.Property(e => e.EsActivo).HasDefaultValue(true, "DF_Cliente_EsActivo");
            entity.Property(e => e.FechaRegistro)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Cliente_FechaRegistro");
            entity.Property(e => e.Nombres).HasMaxLength(100);
            entity.Property(e => e.Rfc)
                .HasMaxLength(13)
                .HasColumnName("RFC");
            entity.Property(e => e.Sexo).HasMaxLength(20);
            entity.Property(e => e.TipoClienteId).HasColumnName("TipoClienteID");

            entity.HasOne(d => d.TipoCliente).WithMany(p => p.Cliente)
                .HasForeignKey(d => d.TipoClienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cliente_TipoCliente");
        });

        modelBuilder.Entity<ClienteCorreo>(entity =>
        {
            entity.HasIndex(e => new { e.ClienteId, e.Correo }, "UQ_ClienteCorreo_Cliente_Correo").IsUnique();

            entity.Property(e => e.ClienteCorreoId).HasColumnName("ClienteCorreoID");
            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.Correo).HasMaxLength(254);
            entity.Property(e => e.FechaAlta)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ClienteCorreo_FechaAlta");
            entity.Property(e => e.FechaVerificacion).HasPrecision(0);

            entity.HasOne(d => d.Cliente).WithMany(p => p.ClienteCorreo)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClienteCorreo_Cliente");
        });

        modelBuilder.Entity<ClienteCupon>(entity =>
        {
            entity.HasIndex(e => new { e.ClienteId, e.CuponId, e.FechaAsignacion }, "UQ_ClienteCupon_Cliente_Cupon_Fecha").IsUnique();

            entity.Property(e => e.ClienteCuponId).HasColumnName("ClienteCuponID");
            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.CuponId).HasColumnName("CuponID");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("DISPONIBLE", "DF_ClienteCupon_Estado");
            entity.Property(e => e.FechaAsignacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ClienteCupon_FechaAsignacion");
            entity.Property(e => e.FechaCanje).HasPrecision(0);
            entity.Property(e => e.VentaId).HasColumnName("VentaID");

            entity.HasOne(d => d.Cliente).WithMany(p => p.ClienteCupon)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClienteCupon_Cliente");

            entity.HasOne(d => d.Cupon).WithMany(p => p.ClienteCupon)
                .HasForeignKey(d => d.CuponId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClienteCupon_Cupon");

            entity.HasOne(d => d.Venta).WithMany(p => p.ClienteCupon)
                .HasForeignKey(d => d.VentaId)
                .HasConstraintName("FK_ClienteCupon_Venta");
        });

        modelBuilder.Entity<ClienteDireccion>(entity =>
        {
            entity.HasIndex(e => new { e.ClienteId, e.DireccionId, e.TipoDireccionId, e.FechaInicio }, "UQ_ClienteDireccion_AsignacionInicio").IsUnique();

            entity.Property(e => e.ClienteDireccionId).HasColumnName("ClienteDireccionID");
            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.DireccionId).HasColumnName("DireccionID");
            entity.Property(e => e.FechaFin).HasPrecision(0);
            entity.Property(e => e.FechaInicio)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ClienteDireccion_FechaInicio");
            entity.Property(e => e.InstruccionesEntrega).HasMaxLength(300);
            entity.Property(e => e.TipoDireccionId).HasColumnName("TipoDireccionID");

            entity.HasOne(d => d.Cliente).WithMany(p => p.ClienteDireccion)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClienteDireccion_Cliente");

            entity.HasOne(d => d.Direccion).WithMany(p => p.ClienteDireccion)
                .HasForeignKey(d => d.DireccionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClienteDireccion_Direccion");

            entity.HasOne(d => d.TipoDireccion).WithMany(p => p.ClienteDireccion)
                .HasForeignKey(d => d.TipoDireccionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClienteDireccion_TipoDireccion");
        });

        modelBuilder.Entity<ClienteProgramaLealtad>(entity =>
        {
            entity.HasIndex(e => new { e.ClienteId, e.ProgramaLealtadId, e.FechaInscripcion }, "UQ_ClienteProgramaLealtad_Cliente_Programa_Fecha").IsUnique();

            entity.Property(e => e.ClienteProgramaLealtadId).HasColumnName("ClienteProgramaLealtadID");
            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("ACTIVO", "DF_ClienteProgramaLealtad_Estado");
            entity.Property(e => e.FechaBaja).HasPrecision(0);
            entity.Property(e => e.FechaInscripcion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ClienteProgramaLealtad_FechaInscripcion");
            entity.Property(e => e.NivelLealtadId).HasColumnName("NivelLealtadID");
            entity.Property(e => e.ProgramaLealtadId).HasColumnName("ProgramaLealtadID");

            entity.HasOne(d => d.Cliente).WithMany(p => p.ClienteProgramaLealtad)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClienteProgramaLealtad_Cliente");

            entity.HasOne(d => d.ProgramaLealtad).WithMany(p => p.ClienteProgramaLealtad)
                .HasForeignKey(d => d.ProgramaLealtadId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClienteProgramaLealtad_ProgramaLealtad");

            entity.HasOne(d => d.NivelLealtad).WithMany(p => p.ClienteProgramaLealtad)
                .HasPrincipalKey(p => new { p.NivelLealtadId, p.ProgramaLealtadId })
                .HasForeignKey(d => new { d.NivelLealtadId, d.ProgramaLealtadId })
                .HasConstraintName("FK_ClienteProgramaLealtad_Nivel_Programa");
        });

        modelBuilder.Entity<ClienteTelefono>(entity =>
        {
            entity.HasIndex(e => new { e.ClienteId, e.Telefono }, "UQ_ClienteTelefono_Cliente_Telefono").IsUnique();

            entity.Property(e => e.ClienteTelefonoId).HasColumnName("ClienteTelefonoID");
            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.FechaAlta)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ClienteTelefono_FechaAlta");
            entity.Property(e => e.FechaVerificacion).HasPrecision(0);
            entity.Property(e => e.Telefono).HasMaxLength(25);
            entity.Property(e => e.TipoTelefono)
                .HasMaxLength(20)
                .HasDefaultValue("MOVIL", "DF_ClienteTelefono_TipoTelefono");

            entity.HasOne(d => d.Cliente).WithMany(p => p.ClienteTelefono)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClienteTelefono_Cliente");
        });

        modelBuilder.Entity<CodigoBarrasProducto>(entity =>
        {
            entity.HasIndex(e => e.CodigoBarras, "UQ_CodigoBarrasProducto_CodigoBarras").IsUnique();

            entity.Property(e => e.CodigoBarrasProductoId).HasColumnName("CodigoBarrasProductoID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_CodigoBarrasProducto_Activo");
            entity.Property(e => e.CodigoBarras).HasMaxLength(30);
            entity.Property(e => e.FechaInicioVigencia).HasDefaultValueSql("(CONVERT([date],sysdatetime()))", "DF_CodigoBarrasProducto_FechaInicio");
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.TipoCodigo).HasMaxLength(12);

            entity.HasOne(d => d.Producto).WithMany(p => p.CodigoBarrasProducto)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CodigoBarrasProducto_Producto");
        });

        modelBuilder.Entity<CodigoPostal>(entity =>
        {
            entity.HasIndex(e => new { e.CodigoPostalId, e.MunicipioId }, "UQ_CodigoPostal_ID_Municipio").IsUnique();

            entity.HasIndex(e => new { e.MunicipioId, e.Codigo }, "UQ_CodigoPostal_Municipio_Codigo").IsUnique();

            entity.Property(e => e.CodigoPostalId).HasColumnName("CodigoPostalID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_CodigoPostal_Activo");
            entity.Property(e => e.Codigo).HasMaxLength(12);
            entity.Property(e => e.Localidad).HasMaxLength(120);
            entity.Property(e => e.MunicipioId).HasColumnName("MunicipioID");

            entity.HasOne(d => d.Municipio).WithMany(p => p.CodigoPostal)
                .HasForeignKey(d => d.MunicipioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CodigoPostal_Municipio");
        });

        modelBuilder.Entity<Colonia>(entity =>
        {
            entity.HasIndex(e => new { e.ColoniaId, e.CodigoPostalId }, "UQ_Colonia_ID_CP").IsUnique();

            entity.HasIndex(e => new { e.MunicipioId, e.CodigoPostalId, e.Nombre }, "UQ_Colonia_Municipio_CP_Nombre").IsUnique();

            entity.Property(e => e.ColoniaId).HasColumnName("ColoniaID");
            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_Colonia_Activa");
            entity.Property(e => e.CodigoPostalId).HasColumnName("CodigoPostalID");
            entity.Property(e => e.MunicipioId).HasColumnName("MunicipioID");
            entity.Property(e => e.Nombre).HasMaxLength(150);
            entity.Property(e => e.TipoAsentamiento).HasMaxLength(40);

            entity.HasOne(d => d.Municipio).WithMany(p => p.Colonia)
                .HasForeignKey(d => d.MunicipioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Colonia_Municipio");

            entity.HasOne(d => d.CodigoPostal).WithMany(p => p.Colonia)
                .HasPrincipalKey(p => new { p.CodigoPostalId, p.MunicipioId })
                .HasForeignKey(d => new { d.CodigoPostalId, d.MunicipioId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Colonia_CodigoPostal_Municipio");
        });

        modelBuilder.Entity<ContactoProveedor>(entity =>
        {
            entity.HasIndex(e => new { e.ProveedorId, e.ContactoProveedorId }, "UQ_ContactoProveedor_ProveedorContacto").IsUnique();

            entity.Property(e => e.ContactoProveedorId).HasColumnName("ContactoProveedorID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_ContactoProveedor_Activo");
            entity.Property(e => e.Apellido).HasMaxLength(150);
            entity.Property(e => e.Correo).HasMaxLength(254);
            entity.Property(e => e.FechaAlta)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_ContactoProveedor_FechaAlta");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.ProveedorId).HasColumnName("ProveedorID");
            entity.Property(e => e.Puesto).HasMaxLength(100);
            entity.Property(e => e.Telefono).HasMaxLength(30);

            entity.HasOne(d => d.Proveedor).WithMany(p => p.ContactoProveedor)
                .HasForeignKey(d => d.ProveedorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ContactoProveedor_Proveedor");
        });

        modelBuilder.Entity<ConteoInventario>(entity =>
        {
            entity.HasIndex(e => new { e.InventarioId, e.NumeroConteo }, "UQ_ConteoInventario_InventarioNumero").IsUnique();

            entity.Property(e => e.ConteoInventarioId).HasColumnName("ConteoInventarioID");
            entity.Property(e => e.CantidadFisica).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CantidadSistema).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.ContadoPorEmpleadoId).HasColumnName("ContadoPorEmpleadoID");
            entity.Property(e => e.Diferencia)
                .HasComputedColumnSql("([CantidadFisica]-[CantidadSistema])", true)
                .HasColumnType("decimal(13, 3)");
            entity.Property(e => e.FechaConteo)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_ConteoInventario_Fecha");
            entity.Property(e => e.InventarioId).HasColumnName("InventarioID");
            entity.Property(e => e.MovimientoInventarioId).HasColumnName("MovimientoInventarioID");
            entity.Property(e => e.NumeroConteo).HasDefaultValue((short)1, "DF_ConteoInventario_Numero");
            entity.Property(e => e.Observaciones).HasMaxLength(500);

            entity.HasOne(d => d.ContadoPorEmpleado).WithMany(p => p.ConteoInventario)
                .HasForeignKey(d => d.ContadoPorEmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ConteoInventario_Empleado");

            entity.HasOne(d => d.Inventario).WithMany(p => p.ConteoInventario)
                .HasForeignKey(d => d.InventarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ConteoInventario_Inventario");

            entity.HasOne(d => d.MovimientoInventario).WithMany(p => p.ConteoInventario)
                .HasForeignKey(d => d.MovimientoInventarioId)
                .HasConstraintName("FK_ConteoInventario_MovimientoInventario");
        });

        modelBuilder.Entity<Cupon>(entity =>
        {
            entity.HasIndex(e => e.Codigo, "UQ_Cupon_Codigo").IsUnique();

            entity.Property(e => e.CuponId).HasColumnName("CuponID");
            entity.Property(e => e.CampanaPromocionalId).HasColumnName("CampanaPromocionalID");
            entity.Property(e => e.Codigo).HasMaxLength(40);
            entity.Property(e => e.CompraMinima).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.EsActivo).HasDefaultValue(true, "DF_Cupon_EsActivo");
            entity.Property(e => e.FechaFin).HasPrecision(0);
            entity.Property(e => e.FechaInicio).HasPrecision(0);
            entity.Property(e => e.LimiteUsosPorCliente).HasDefaultValue(1, "DF_Cupon_LimiteUsosPorCliente");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.TipoBeneficio).HasMaxLength(20);
            entity.Property(e => e.ValorBeneficio).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.CampanaPromocional).WithMany(p => p.Cupon)
                .HasForeignKey(d => d.CampanaPromocionalId)
                .HasConstraintName("FK_Cupon_CampanaPromocional");
        });

        modelBuilder.Entity<Departamento>(entity =>
        {
            entity.HasIndex(e => new { e.EmpresaId, e.CodigoDepartamento }, "UQ_Departamento_Empresa_Codigo").IsUnique();

            entity.Property(e => e.DepartamentoId).HasColumnName("DepartamentoID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Departamento_Activo");
            entity.Property(e => e.CodigoDepartamento).HasMaxLength(30);
            entity.Property(e => e.DepartamentoSuperiorId).HasColumnName("DepartamentoSuperiorID");
            entity.Property(e => e.Descripcion).HasMaxLength(300);
            entity.Property(e => e.EmpresaId).HasColumnName("EmpresaID");
            entity.Property(e => e.Nombre).HasMaxLength(120);
            entity.Property(e => e.SucursalId).HasColumnName("SucursalID");

            entity.HasOne(d => d.DepartamentoSuperior).WithMany(p => p.InverseDepartamentoSuperior)
                .HasForeignKey(d => d.DepartamentoSuperiorId)
                .HasConstraintName("FK_Departamento_DepartamentoSuperior");

            entity.HasOne(d => d.Empresa).WithMany(p => p.Departamento)
                .HasForeignKey(d => d.EmpresaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Departamento_Empresa");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Departamento)
                .HasForeignKey(d => d.SucursalId)
                .HasConstraintName("FK_Departamento_Sucursal");
        });

        modelBuilder.Entity<DetalleDevolucion>(entity =>
        {
            entity.Property(e => e.DetalleDevolucionId).HasColumnName("DetalleDevolucionID");
            entity.Property(e => e.Cantidad).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CondicionProducto)
                .HasMaxLength(30)
                .HasDefaultValue("Sin revisar", "DF_DetalleDevolucion_Condicion");
            entity.Property(e => e.DetalleVentaId).HasColumnName("DetalleVentaID");
            entity.Property(e => e.DevolucionId).HasColumnName("DevolucionID");
            entity.Property(e => e.ImporteImpuesto).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Observaciones).HasMaxLength(300);
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");

            entity.HasOne(d => d.DetalleVenta).WithMany(p => p.DetalleDevolucion)
                .HasForeignKey(d => d.DetalleVentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleDevolucion_DetalleVenta");

            entity.HasOne(d => d.Devolucion).WithMany(p => p.DetalleDevolucion)
                .HasForeignKey(d => d.DevolucionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleDevolucion_Devolucion");

            entity.HasOne(d => d.Producto).WithMany(p => p.DetalleDevolucion)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleDevolucion_Producto");
        });

        modelBuilder.Entity<DetalleOrdenCompra>(entity =>
        {
            entity.HasIndex(e => new { e.DetalleOrdenCompraId, e.ProductoId }, "UQ_DetalleOrdenCompra_IDProducto").IsUnique();

            entity.HasIndex(e => new { e.OrdenCompraId, e.NumeroLinea }, "UQ_DetalleOrdenCompra_OrdenLinea").IsUnique();

            entity.Property(e => e.DetalleOrdenCompraId).HasColumnName("DetalleOrdenCompraID");
            entity.Property(e => e.CantidadSolicitada).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CostoUnitario).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.DescuentoPorcentaje).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ImpuestoPorcentaje).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.OrdenCompraId).HasColumnName("OrdenCompraID");
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.ProductoProveedorId).HasColumnName("ProductoProveedorID");

            entity.HasOne(d => d.OrdenCompra).WithMany(p => p.DetalleOrdenCompra)
                .HasForeignKey(d => d.OrdenCompraId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleOrdenCompra_OrdenCompra");

            entity.HasOne(d => d.Producto).WithMany(p => p.DetalleOrdenCompra)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleOrdenCompra_Producto");

            entity.HasOne(d => d.ProductoProveedor).WithMany(p => p.DetalleOrdenCompra)
                .HasPrincipalKey(p => new { p.ProductoProveedorId, p.ProductoId })
                .HasForeignKey(d => new { d.ProductoProveedorId, d.ProductoId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleOrdenCompra_ProductoProveedor");
        });

        modelBuilder.Entity<DetallePedido>(entity =>
        {
            entity.HasIndex(e => new { e.PedidoId, e.NumeroLinea }, "UQ_DetallePedido_Pedido_Linea").IsUnique();

            entity.Property(e => e.DetallePedidoId).HasColumnName("DetallePedidoID");
            entity.Property(e => e.Cantidad).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.DescuentoImporte).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ImpuestoImporte).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Nota).HasMaxLength(250);
            entity.Property(e => e.PedidoId).HasColumnName("PedidoID");
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.TotalLinea).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.UnidadMedidaId).HasColumnName("UnidadMedidaID");

            entity.HasOne(d => d.Pedido).WithMany(p => p.DetallePedido)
                .HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetallePedido_Pedido");

            entity.HasOne(d => d.Producto).WithMany(p => p.DetallePedido)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetallePedido_Producto");

            entity.HasOne(d => d.UnidadMedida).WithMany(p => p.DetallePedido)
                .HasForeignKey(d => d.UnidadMedidaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetallePedido_UnidadMedida");
        });

        modelBuilder.Entity<DetalleRecepcion>(entity =>
        {
            entity.HasIndex(e => new { e.RecepcionCompraId, e.NumeroLinea }, "UQ_DetalleRecepcion_RecepcionLinea").IsUnique();

            entity.Property(e => e.DetalleRecepcionId).HasColumnName("DetalleRecepcionID");
            entity.Property(e => e.CantidadRechazada).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CantidadRecibida).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.DetalleOrdenCompraId).HasColumnName("DetalleOrdenCompraID");
            entity.Property(e => e.Lote).HasMaxLength(60);
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.RecepcionCompraId).HasColumnName("RecepcionCompraID");

            entity.HasOne(d => d.RecepcionCompra).WithMany(p => p.DetalleRecepcion)
                .HasForeignKey(d => d.RecepcionCompraId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleRecepcion_RecepcionCompra");

            entity.HasOne(d => d.DetalleOrdenCompra).WithMany(p => p.DetalleRecepcion)
                .HasPrincipalKey(p => new { p.DetalleOrdenCompraId, p.ProductoId })
                .HasForeignKey(d => new { d.DetalleOrdenCompraId, d.ProductoId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleRecepcion_DetalleOrdenProducto");
        });

        modelBuilder.Entity<DetalleSolicitudReabastecimiento>(entity =>
        {
            entity.Property(e => e.DetalleSolicitudReabastecimientoId).HasColumnName("DetalleSolicitudReabastecimientoID");
            entity.Property(e => e.CantidadAprobada).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CantidadRecibida).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CantidadSolicitada).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.DetalleOrdenCompraId).HasColumnName("DetalleOrdenCompraID");
            entity.Property(e => e.Observaciones).HasMaxLength(500);
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.SolicitudReabastecimientoId).HasColumnName("SolicitudReabastecimientoID");

            entity.HasOne(d => d.DetalleOrdenCompra).WithMany(p => p.DetalleSolicitudReabastecimiento)
                .HasForeignKey(d => d.DetalleOrdenCompraId)
                .HasConstraintName("FK_DetalleSolicitudReabastecimiento_DetalleOrdenCompra");

            entity.HasOne(d => d.Producto).WithMany(p => p.DetalleSolicitudReabastecimiento)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleSolicitudReabastecimiento_Producto");

            entity.HasOne(d => d.SolicitudReabastecimiento).WithMany(p => p.DetalleSolicitudReabastecimiento)
                .HasForeignKey(d => d.SolicitudReabastecimientoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleSolicitudReabastecimiento_Solicitud");
        });

        modelBuilder.Entity<DetalleVenta>(entity =>
        {
            entity.HasIndex(e => new { e.VentaId, e.NumeroLinea }, "UQ_DetalleVenta_Venta_Linea").IsUnique();

            entity.Property(e => e.DetalleVentaId).HasColumnName("DetalleVentaID");
            entity.Property(e => e.Cantidad).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Descuento).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Impuesto).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.PrecioUnitario).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.TotalLinea).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.UnidadMedidaVenta).HasMaxLength(30);
            entity.Property(e => e.VentaId).HasColumnName("VentaID");

            entity.HasOne(d => d.Producto).WithMany(p => p.DetalleVenta)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleVenta_Producto");

            entity.HasOne(d => d.Venta).WithMany(p => p.DetalleVenta)
                .HasForeignKey(d => d.VentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DetalleVenta_Venta");
        });

        modelBuilder.Entity<Devolucion>(entity =>
        {
            entity.HasIndex(e => e.NumeroDevolucion, "UQ_Devolucion_NumeroDevolucion").IsUnique();

            entity.Property(e => e.DevolucionId).HasColumnName("DevolucionID");
            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.EmpleadoId).HasColumnName("EmpleadoID");
            entity.Property(e => e.EstadoDevolucionId).HasColumnName("EstadoDevolucionID");
            entity.Property(e => e.FechaResolucion).HasPrecision(0);
            entity.Property(e => e.FechaSolicitud)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Devolucion_FechaSolicitud");
            entity.Property(e => e.MotivoDevolucionId).HasColumnName("MotivoDevolucionID");
            entity.Property(e => e.NumeroDevolucion).HasMaxLength(30);
            entity.Property(e => e.Observaciones).HasMaxLength(500);
            entity.Property(e => e.PedidoId).HasColumnName("PedidoID");
            entity.Property(e => e.SucursalId).HasColumnName("SucursalID");
            entity.Property(e => e.TipoDevolucionId).HasColumnName("TipoDevolucionID");
            entity.Property(e => e.VentaId).HasColumnName("VentaID");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Devolucion)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK_Devolucion_Cliente");

            entity.HasOne(d => d.Empleado).WithMany(p => p.Devolucion)
                .HasForeignKey(d => d.EmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Devolucion_Empleado");

            entity.HasOne(d => d.EstadoDevolucion).WithMany(p => p.Devolucion)
                .HasForeignKey(d => d.EstadoDevolucionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Devolucion_EstadoDevolucion");

            entity.HasOne(d => d.MotivoDevolucion).WithMany(p => p.Devolucion)
                .HasForeignKey(d => d.MotivoDevolucionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Devolucion_MotivoDevolucion");

            entity.HasOne(d => d.Pedido).WithMany(p => p.Devolucion)
                .HasForeignKey(d => d.PedidoId)
                .HasConstraintName("FK_Devolucion_Pedido");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Devolucion)
                .HasForeignKey(d => d.SucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Devolucion_Sucursal");

            entity.HasOne(d => d.TipoDevolucion).WithMany(p => p.Devolucion)
                .HasForeignKey(d => d.TipoDevolucionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Devolucion_TipoDevolucion");

            entity.HasOne(d => d.Venta).WithMany(p => p.Devolucion)
                .HasForeignKey(d => d.VentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Devolucion_Venta");
        });

        modelBuilder.Entity<Direccion>(entity =>
        {
            entity.Property(e => e.DireccionId).HasColumnName("DireccionID");
            entity.Property(e => e.Calle).HasMaxLength(150);
            entity.Property(e => e.CodigoPostalId).HasColumnName("CodigoPostalID");
            entity.Property(e => e.ColoniaId).HasColumnName("ColoniaID");
            entity.Property(e => e.FechaValidacion).HasPrecision(0);
            entity.Property(e => e.Latitud).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.Longitud).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.NumeroExterior).HasMaxLength(20);
            entity.Property(e => e.NumeroInterior).HasMaxLength(20);
            entity.Property(e => e.Referencias).HasMaxLength(500);

            entity.HasOne(d => d.CodigoPostal).WithMany(p => p.Direccion)
                .HasForeignKey(d => d.CodigoPostalId)
                .HasConstraintName("FK_Direccion_CodigoPostal");

            entity.HasOne(d => d.Colonia).WithMany(p => p.Direccion)
                .HasPrincipalKey(p => new { p.ColoniaId, p.CodigoPostalId })
                .HasForeignKey(d => new { d.ColoniaId, d.CodigoPostalId })
                .HasConstraintName("FK_Direccion_Colonia_CodigoPostal");
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasIndex(e => new { e.EmpresaId, e.NumeroEmpleado }, "UQ_Empleado_Empresa_Numero").IsUnique();

            entity.Property(e => e.EmpleadoId).HasColumnName("EmpleadoID");
            entity.Property(e => e.ApellidoMaterno).HasMaxLength(80);
            entity.Property(e => e.ApellidoPaterno).HasMaxLength(80);
            entity.Property(e => e.CorreoCorporativo).HasMaxLength(254);
            entity.Property(e => e.EmpresaId).HasColumnName("EmpresaID");
            entity.Property(e => e.EstadoLaboral)
                .HasMaxLength(20)
                .HasDefaultValue("Activo", "DF_Empleado_EstadoLaboral");
            entity.Property(e => e.FechaAlta)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Empleado_FechaAlta");
            entity.Property(e => e.JefeEmpleadoId).HasColumnName("JefeEmpleadoID");
            entity.Property(e => e.Nombres).HasMaxLength(100);
            entity.Property(e => e.NumeroEmpleado).HasMaxLength(30);
            entity.Property(e => e.Telefono).HasMaxLength(30);

            entity.HasOne(d => d.Empresa).WithMany(p => p.Empleado)
                .HasForeignKey(d => d.EmpresaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Empleado_Empresa");

            entity.HasOne(d => d.JefeEmpleado).WithMany(p => p.InverseJefeEmpleado)
                .HasForeignKey(d => d.JefeEmpleadoId)
                .HasConstraintName("FK_Empleado_JefeEmpleado");
        });

        modelBuilder.Entity<EmpleadoDepartamento>(entity =>
        {
            entity.HasKey(e => new { e.EmpleadoId, e.DepartamentoId, e.FechaInicio });

            entity.Property(e => e.EmpleadoId).HasColumnName("EmpleadoID");
            entity.Property(e => e.DepartamentoId).HasColumnName("DepartamentoID");
            entity.Property(e => e.PuestoId).HasColumnName("PuestoID");
            entity.Property(e => e.TipoAsignacion)
                .HasMaxLength(20)
                .HasDefaultValue("Principal", "DF_EmpleadoDepartamento_Tipo");

            entity.HasOne(d => d.Departamento).WithMany(p => p.EmpleadoDepartamento)
                .HasForeignKey(d => d.DepartamentoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpleadoDepartamento_Departamento");

            entity.HasOne(d => d.Empleado).WithMany(p => p.EmpleadoDepartamento)
                .HasForeignKey(d => d.EmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpleadoDepartamento_Empleado");

            entity.HasOne(d => d.Puesto).WithMany(p => p.EmpleadoDepartamento)
                .HasPrincipalKey(p => new { p.PuestoId, p.DepartamentoId })
                .HasForeignKey(d => new { d.PuestoId, d.DepartamentoId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpleadoDepartamento_Puesto_Departamento");
        });

        modelBuilder.Entity<EmpleadoDireccion>(entity =>
        {
            entity.HasIndex(e => new { e.EmpleadoId, e.DireccionId, e.TipoDireccionId, e.FechaInicio }, "UQ_EmpleadoDireccion_AsignacionInicio").IsUnique();

            entity.Property(e => e.EmpleadoDireccionId).HasColumnName("EmpleadoDireccionID");
            entity.Property(e => e.DireccionId).HasColumnName("DireccionID");
            entity.Property(e => e.EmpleadoId).HasColumnName("EmpleadoID");
            entity.Property(e => e.FechaFin).HasPrecision(0);
            entity.Property(e => e.FechaInicio)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_EmpleadoDireccion_FechaInicio");
            entity.Property(e => e.TipoDireccionId).HasColumnName("TipoDireccionID");

            entity.HasOne(d => d.Direccion).WithMany(p => p.EmpleadoDireccion)
                .HasForeignKey(d => d.DireccionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpleadoDireccion_Direccion");

            entity.HasOne(d => d.Empleado).WithMany(p => p.EmpleadoDireccion)
                .HasForeignKey(d => d.EmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpleadoDireccion_Empleado");

            entity.HasOne(d => d.TipoDireccion).WithMany(p => p.EmpleadoDireccion)
                .HasForeignKey(d => d.TipoDireccionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpleadoDireccion_TipoDireccion");
        });

        modelBuilder.Entity<EmpleadoSucursal>(entity =>
        {
            entity.HasKey(e => new { e.EmpleadoId, e.SucursalId, e.FechaInicio });

            entity.Property(e => e.EmpleadoId).HasColumnName("EmpleadoID");
            entity.Property(e => e.SucursalId).HasColumnName("SucursalID");
            entity.Property(e => e.MotivoAsignacion).HasMaxLength(200);

            entity.HasOne(d => d.Empleado).WithMany(p => p.EmpleadoSucursal)
                .HasForeignKey(d => d.EmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpleadoSucursal_Empleado");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.EmpleadoSucursal)
                .HasForeignKey(d => d.SucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmpleadoSucursal_Sucursal");
        });

        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.HasIndex(e => e.Rfc, "UQ_Empresa_RFC").IsUnique();

            entity.Property(e => e.EmpresaId).HasColumnName("EmpresaID");
            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_Empresa_Activa");
            entity.Property(e => e.CorreoContacto).HasMaxLength(254);
            entity.Property(e => e.FechaAlta)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Empresa_FechaAlta");
            entity.Property(e => e.NombreComercial).HasMaxLength(160);
            entity.Property(e => e.RazonSocial).HasMaxLength(200);
            entity.Property(e => e.Rfc)
                .HasMaxLength(13)
                .HasColumnName("RFC");
            entity.Property(e => e.TelefonoContacto).HasMaxLength(30);
        });

        modelBuilder.Entity<Entrega>(entity =>
        {
            entity.HasIndex(e => e.CodigoSeguimiento, "UQ_Entrega_CodigoSeguimiento").IsUnique();

            entity.HasIndex(e => e.PedidoId, "UQ_Entrega_Pedido").IsUnique();

            entity.Property(e => e.EntregaId).HasColumnName("EntregaID");
            entity.Property(e => e.CodigoSeguimiento).HasMaxLength(40);
            entity.Property(e => e.EstadoEntrega)
                .HasMaxLength(20)
                .HasDefaultValue("Pendiente", "DF_Entrega_EstadoEntrega");
            entity.Property(e => e.FechaAsignacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Entrega_FechaAsignacion");
            entity.Property(e => e.FechaEntregaEstimada).HasPrecision(0);
            entity.Property(e => e.FechaEntregada).HasPrecision(0);
            entity.Property(e => e.FechaSalida).HasPrecision(0);
            entity.Property(e => e.Observaciones).HasMaxLength(500);
            entity.Property(e => e.PedidoId).HasColumnName("PedidoID");
            entity.Property(e => e.RecibidoPor).HasMaxLength(120);

            entity.HasOne(d => d.Pedido).WithOne(p => p.Entrega)
                .HasForeignKey<Entrega>(d => d.PedidoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Entrega_Pedido");
        });

        modelBuilder.Entity<Estado>(entity =>
        {
            entity.HasIndex(e => new { e.PaisId, e.ClaveEstado }, "UQ_Estado_Pais_Clave").IsUnique();

            entity.HasIndex(e => new { e.PaisId, e.Nombre }, "UQ_Estado_Pais_Nombre").IsUnique();

            entity.Property(e => e.EstadoId).HasColumnName("EstadoID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Estado_Activo");
            entity.Property(e => e.ClaveEstado).HasMaxLength(10);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.PaisId).HasColumnName("PaisID");

            entity.HasOne(d => d.Pais).WithMany(p => p.Estado)
                .HasForeignKey(d => d.PaisId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Estado_Pais");
        });

        modelBuilder.Entity<EstadoDevolucion>(entity =>
        {
            entity.HasIndex(e => e.CodigoEstado, "UQ_EstadoDevolucion_CodigoEstado").IsUnique();

            entity.HasIndex(e => e.Nombre, "UQ_EstadoDevolucion_Nombre").IsUnique();

            entity.Property(e => e.EstadoDevolucionId).HasColumnName("EstadoDevolucionID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_EstadoDevolucion_Activo");
            entity.Property(e => e.CodigoEstado).HasMaxLength(20);
            entity.Property(e => e.Nombre).HasMaxLength(60);
        });

        modelBuilder.Entity<EstadoPedido>(entity =>
        {
            entity.HasIndex(e => e.CodigoEstado, "UQ_EstadoPedido_CodigoEstado").IsUnique();

            entity.HasIndex(e => e.NombreEstado, "UQ_EstadoPedido_NombreEstado").IsUnique();

            entity.Property(e => e.EstadoPedidoId).HasColumnName("EstadoPedidoID");
            entity.Property(e => e.CodigoEstado).HasMaxLength(30);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.EsActivo).HasDefaultValue(true, "DF_EstadoPedido_EsActivo");
            entity.Property(e => e.NombreEstado).HasMaxLength(60);
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.Property(e => e.FacturaId).HasColumnName("FacturaID");
            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.EstadoFactura)
                .HasMaxLength(20)
                .HasDefaultValue("EMITIDA", "DF_Factura_Estado");
            entity.Property(e => e.FechaEmision)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Factura_FechaEmision");
            entity.Property(e => e.Folio).HasMaxLength(40);
            entity.Property(e => e.FolioFiscal).HasMaxLength(40);
            entity.Property(e => e.ImpuestoTotal).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Serie).HasMaxLength(25);
            entity.Property(e => e.Subtotal).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Total).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Uuidfiscal).HasColumnName("UUIDFiscal");
            entity.Property(e => e.VentaId).HasColumnName("VentaID");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Factura)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK_Factura_Cliente");

            entity.HasOne(d => d.Venta).WithMany(p => p.Factura)
                .HasForeignKey(d => d.VentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Factura_Venta");
        });

        modelBuilder.Entity<HistorialEstadoPedido>(entity =>
        {
            entity.Property(e => e.HistorialEstadoPedidoId).HasColumnName("HistorialEstadoPedidoID");
            entity.Property(e => e.Comentario).HasMaxLength(500);
            entity.Property(e => e.EstadoPedidoAnteriorId).HasColumnName("EstadoPedidoAnteriorID");
            entity.Property(e => e.EstadoPedidoId).HasColumnName("EstadoPedidoID");
            entity.Property(e => e.FechaCambio)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_HistorialEstadoPedido_FechaCambio");
            entity.Property(e => e.PedidoId).HasColumnName("PedidoID");
            entity.Property(e => e.UsuarioSistemaId).HasColumnName("UsuarioSistemaID");

            entity.HasOne(d => d.EstadoPedidoAnterior).WithMany(p => p.HistorialEstadoPedidoEstadoPedidoAnterior)
                .HasForeignKey(d => d.EstadoPedidoAnteriorId)
                .HasConstraintName("FK_HistorialEstadoPedido_EstadoAnterior");

            entity.HasOne(d => d.EstadoPedido).WithMany(p => p.HistorialEstadoPedidoEstadoPedido)
                .HasForeignKey(d => d.EstadoPedidoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialEstadoPedido_EstadoNuevo");

            entity.HasOne(d => d.Pedido).WithMany(p => p.HistorialEstadoPedido)
                .HasForeignKey(d => d.PedidoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialEstadoPedido_Pedido");

            entity.HasOne(d => d.UsuarioSistema).WithMany(p => p.HistorialEstadoPedido)
                .HasForeignKey(d => d.UsuarioSistemaId)
                .HasConstraintName("FK_HistorialEstadoPedido_Usuario");
        });

        modelBuilder.Entity<HistorialPrecio>(entity =>
        {
            entity.Property(e => e.HistorialPrecioId).HasColumnName("HistorialPrecioID");
            entity.Property(e => e.EmpleadoId).HasColumnName("EmpleadoID");
            entity.Property(e => e.FechaEfectiva).HasPrecision(0);
            entity.Property(e => e.FechaRegistro)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_HistorialPrecio_FechaRegistro");
            entity.Property(e => e.Motivo).HasMaxLength(250);
            entity.Property(e => e.PrecioAnterior).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.PrecioNuevo).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.PrecioProductoId).HasColumnName("PrecioProductoID");

            entity.HasOne(d => d.Empleado).WithMany(p => p.HistorialPrecio)
                .HasForeignKey(d => d.EmpleadoId)
                .HasConstraintName("FK_HistorialPrecio_Empleado");

            entity.HasOne(d => d.PrecioProducto).WithMany(p => p.HistorialPrecio)
                .HasForeignKey(d => d.PrecioProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistorialPrecio_PrecioProducto");
        });

        modelBuilder.Entity<Impuesto>(entity =>
        {
            entity.HasIndex(e => new { e.CodigoImpuesto, e.FechaInicioVigencia }, "UQ_Impuesto_Codigo_Inicio").IsUnique();

            entity.Property(e => e.ImpuestoId).HasColumnName("ImpuestoID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Impuesto_Activo");
            entity.Property(e => e.CodigoImpuesto).HasMaxLength(20);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.TasaPorcentaje).HasColumnType("decimal(7, 4)");
            entity.Property(e => e.TipoImpuesto).HasMaxLength(12);
        });

        modelBuilder.Entity<Incidencia>(entity =>
        {
            entity.Property(e => e.IncidenciaId).HasColumnName("IncidenciaID");
            entity.Property(e => e.AlmacenId).HasColumnName("AlmacenID");
            entity.Property(e => e.Asunto).HasMaxLength(200);
            entity.Property(e => e.CampanaPromocionalId).HasColumnName("CampanaPromocionalID");
            entity.Property(e => e.CerradoPorUsuarioSistemaId).HasColumnName("CerradoPorUsuarioSistemaID");
            entity.Property(e => e.Descripcion).HasMaxLength(2000);
            entity.Property(e => e.DevolucionId).HasColumnName("DevolucionID");
            entity.Property(e => e.EntregaId).HasColumnName("EntregaID");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("Abierta", "DF_Incidencia_Estado");
            entity.Property(e => e.FacturaId).HasColumnName("FacturaID");
            entity.Property(e => e.FechaLimiteResolucion).HasPrecision(0);
            entity.Property(e => e.FechaReporte)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Incidencia_FechaReporte");
            entity.Property(e => e.FechaResolucion).HasPrecision(0);
            entity.Property(e => e.MovimientoInventarioId).HasColumnName("MovimientoInventarioID");
            entity.Property(e => e.OrdenCompraId).HasColumnName("OrdenCompraID");
            entity.Property(e => e.PagoVentaId).HasColumnName("PagoVentaID");
            entity.Property(e => e.PedidoId).HasColumnName("PedidoID");
            entity.Property(e => e.Prioridad).HasDefaultValue((byte)3, "DF_Incidencia_Prioridad");
            entity.Property(e => e.RecepcionCompraId).HasColumnName("RecepcionCompraID");
            entity.Property(e => e.ReembolsoId).HasColumnName("ReembolsoID");
            entity.Property(e => e.Resolucion).HasMaxLength(2000);
            entity.Property(e => e.SucursalId).HasColumnName("SucursalID");
            entity.Property(e => e.TipoIncidenciaId).HasColumnName("TipoIncidenciaID");
            entity.Property(e => e.UsuarioAsignadoId).HasColumnName("UsuarioAsignadoID");
            entity.Property(e => e.UsuarioReportaId).HasColumnName("UsuarioReportaID");
            entity.Property(e => e.VentaId).HasColumnName("VentaID");

            entity.HasOne(d => d.Almacen).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.AlmacenId)
                .HasConstraintName("FK_Incidencia_Almacen");

            entity.HasOne(d => d.CampanaPromocional).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.CampanaPromocionalId)
                .HasConstraintName("FK_Incidencia_CampanaPromocional");

            entity.HasOne(d => d.CerradoPorUsuarioSistema).WithMany(p => p.IncidenciaCerradoPorUsuarioSistema)
                .HasForeignKey(d => d.CerradoPorUsuarioSistemaId)
                .HasConstraintName("FK_Incidencia_CerradoPorUsuarioSistema");

            entity.HasOne(d => d.Devolucion).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.DevolucionId)
                .HasConstraintName("FK_Incidencia_Devolucion");

            entity.HasOne(d => d.Entrega).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.EntregaId)
                .HasConstraintName("FK_Incidencia_Entrega");

            entity.HasOne(d => d.Factura).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.FacturaId)
                .HasConstraintName("FK_Incidencia_Factura");

            entity.HasOne(d => d.MovimientoInventario).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.MovimientoInventarioId)
                .HasConstraintName("FK_Incidencia_MovimientoInventario");

            entity.HasOne(d => d.OrdenCompra).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.OrdenCompraId)
                .HasConstraintName("FK_Incidencia_OrdenCompra");

            entity.HasOne(d => d.PagoVenta).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.PagoVentaId)
                .HasConstraintName("FK_Incidencia_PagoVenta");

            entity.HasOne(d => d.Pedido).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.PedidoId)
                .HasConstraintName("FK_Incidencia_Pedido");

            entity.HasOne(d => d.RecepcionCompra).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.RecepcionCompraId)
                .HasConstraintName("FK_Incidencia_RecepcionCompra");

            entity.HasOne(d => d.Reembolso).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.ReembolsoId)
                .HasConstraintName("FK_Incidencia_Reembolso");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.SucursalId)
                .HasConstraintName("FK_Incidencia_Sucursal");

            entity.HasOne(d => d.TipoIncidencia).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.TipoIncidenciaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Incidencia_TipoIncidencia");

            entity.HasOne(d => d.UsuarioAsignado).WithMany(p => p.IncidenciaUsuarioAsignado)
                .HasForeignKey(d => d.UsuarioAsignadoId)
                .HasConstraintName("FK_Incidencia_UsuarioAsignado");

            entity.HasOne(d => d.UsuarioReporta).WithMany(p => p.IncidenciaUsuarioReporta)
                .HasForeignKey(d => d.UsuarioReportaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Incidencia_UsuarioReporta");

            entity.HasOne(d => d.Venta).WithMany(p => p.Incidencia)
                .HasForeignKey(d => d.VentaId)
                .HasConstraintName("FK_Incidencia_Venta");
        });

        modelBuilder.Entity<InspeccionDevolucion>(entity =>
        {
            entity.Property(e => e.InspeccionDevolucionId).HasColumnName("InspeccionDevolucionID");
            entity.Property(e => e.DevolucionId).HasColumnName("DevolucionID");
            entity.Property(e => e.EmpleadoId).HasColumnName("EmpleadoID");
            entity.Property(e => e.FechaInspeccion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_InspeccionDevolucion_Fecha");
            entity.Property(e => e.Observaciones).HasMaxLength(500);
            entity.Property(e => e.Resultado).HasMaxLength(20);

            entity.HasOne(d => d.Devolucion).WithMany(p => p.InspeccionDevolucion)
                .HasForeignKey(d => d.DevolucionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InspeccionDevolucion_Devolucion");

            entity.HasOne(d => d.Empleado).WithMany(p => p.InspeccionDevolucion)
                .HasForeignKey(d => d.EmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InspeccionDevolucion_Empleado");
        });

        modelBuilder.Entity<Inventario>(entity =>
        {
            entity.HasIndex(e => new { e.AlmacenId, e.ProductoId }, "UQ_Inventario_AlmacenProducto").IsUnique();

            entity.Property(e => e.InventarioId).HasColumnName("InventarioID");
            entity.Property(e => e.AlmacenId).HasColumnName("AlmacenID");
            entity.Property(e => e.CantidadReservada).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Existencia).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.FechaUltimoMovimiento).HasPrecision(0);
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.PuntoReorden).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.StockSeguridad).HasColumnType("decimal(12, 3)");

            entity.HasOne(d => d.Almacen).WithMany(p => p.Inventario)
                .HasForeignKey(d => d.AlmacenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inventario_Almacen");

            entity.HasOne(d => d.Producto).WithMany(p => p.Inventario)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Inventario_Producto");
        });

        modelBuilder.Entity<ListaPrecio>(entity =>
        {
            entity.HasIndex(e => e.CodigoLista, "UQ_ListaPrecio_CodigoLista").IsUnique();

            entity.Property(e => e.ListaPrecioId).HasColumnName("ListaPrecioID");
            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_ListaPrecio_Activa");
            entity.Property(e => e.CodigoLista).HasMaxLength(30);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_ListaPrecio_FechaCreacion");
            entity.Property(e => e.Moneda)
                .HasMaxLength(3)
                .HasDefaultValue("MXN", "DF_ListaPrecio_Moneda");
            entity.Property(e => e.Nombre).HasMaxLength(120);
            entity.Property(e => e.TipoLista)
                .HasMaxLength(20)
                .HasDefaultValue("GENERAL", "DF_ListaPrecio_Tipo");
        });

        modelBuilder.Entity<Marca>(entity =>
        {
            entity.HasIndex(e => e.CodigoMarca, "UQ_Marca_Codigo").IsUnique();

            entity.HasIndex(e => e.Nombre, "UQ_Marca_Nombre").IsUnique();

            entity.Property(e => e.MarcaId).HasColumnName("MarcaID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Marca_Activo");
            entity.Property(e => e.CodigoMarca).HasMaxLength(30);
            entity.Property(e => e.Nombre).HasMaxLength(120);
            entity.Property(e => e.PaisOrigen).HasMaxLength(80);
            entity.Property(e => e.SitioWeb).HasMaxLength(300);
        });

        modelBuilder.Entity<MetodoPago>(entity =>
        {
            entity.HasIndex(e => e.CodigoMetodo, "UQ_MetodoPago_Codigo").IsUnique();

            entity.HasIndex(e => e.Nombre, "UQ_MetodoPago_Nombre").IsUnique();

            entity.Property(e => e.MetodoPagoId).HasColumnName("MetodoPagoID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_MetodoPago_Activo");
            entity.Property(e => e.CodigoMetodo).HasMaxLength(20);
            entity.Property(e => e.Nombre).HasMaxLength(60);
        });

        modelBuilder.Entity<MetodoReembolso>(entity =>
        {
            entity.HasIndex(e => e.CodigoMetodo, "UQ_MetodoReembolso_CodigoMetodo").IsUnique();

            entity.HasIndex(e => e.Nombre, "UQ_MetodoReembolso_Nombre").IsUnique();

            entity.Property(e => e.MetodoReembolsoId).HasColumnName("MetodoReembolsoID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_MetodoReembolso_Activo");
            entity.Property(e => e.CodigoMetodo).HasMaxLength(20);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.Nombre).HasMaxLength(60);
        });

        modelBuilder.Entity<MotivoDevolucion>(entity =>
        {
            entity.HasIndex(e => e.CodigoMotivo, "UQ_MotivoDevolucion_CodigoMotivo").IsUnique();

            entity.HasIndex(e => e.Nombre, "UQ_MotivoDevolucion_Nombre").IsUnique();

            entity.Property(e => e.MotivoDevolucionId).HasColumnName("MotivoDevolucionID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_MotivoDevolucion_Activo");
            entity.Property(e => e.CodigoMotivo).HasMaxLength(20);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<MovimientoInventario>(entity =>
        {
            entity.Property(e => e.MovimientoInventarioId).HasColumnName("MovimientoInventarioID");
            entity.Property(e => e.AlmacenId).HasColumnName("AlmacenID");
            entity.Property(e => e.Cantidad).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.ConteoInventarioId).HasColumnName("ConteoInventarioID");
            entity.Property(e => e.DetalleDevolucionId).HasColumnName("DetalleDevolucionID");
            entity.Property(e => e.DetallePedidoId).HasColumnName("DetallePedidoID");
            entity.Property(e => e.DetalleRecepcionId).HasColumnName("DetalleRecepcionID");
            entity.Property(e => e.DetalleSolicitudReabastecimientoId).HasColumnName("DetalleSolicitudReabastecimientoID");
            entity.Property(e => e.DetalleVentaId).HasColumnName("DetalleVentaID");
            entity.Property(e => e.ExistenciaAnterior).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.ExistenciaPosterior).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.FechaMovimiento)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_MovimientoInventario_FechaMovimiento");
            entity.Property(e => e.Motivo).HasMaxLength(500);
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.TipoMovimiento).HasMaxLength(30);
            entity.Property(e => e.TransferenciaId).HasColumnName("TransferenciaID");
            entity.Property(e => e.UsuarioSistemaId).HasColumnName("UsuarioSistemaID");

            entity.HasOne(d => d.Almacen).WithMany(p => p.MovimientoInventario)
                .HasForeignKey(d => d.AlmacenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoInventario_Almacen");

            entity.HasOne(d => d.ConteoInventarioNavigation).WithMany(p => p.MovimientoInventarioNavigation)
                .HasForeignKey(d => d.ConteoInventarioId)
                .HasConstraintName("FK_MovimientoInventario_ConteoInventario");

            entity.HasOne(d => d.DetalleDevolucion).WithMany(p => p.MovimientoInventario)
                .HasForeignKey(d => d.DetalleDevolucionId)
                .HasConstraintName("FK_MovimientoInventario_DetalleDevolucion");

            entity.HasOne(d => d.DetallePedido).WithMany(p => p.MovimientoInventario)
                .HasForeignKey(d => d.DetallePedidoId)
                .HasConstraintName("FK_MovimientoInventario_DetallePedido");

            entity.HasOne(d => d.DetalleRecepcion).WithMany(p => p.MovimientoInventario)
                .HasForeignKey(d => d.DetalleRecepcionId)
                .HasConstraintName("FK_MovimientoInventario_DetalleRecepcion");

            entity.HasOne(d => d.DetalleSolicitudReabastecimiento).WithMany(p => p.MovimientoInventario)
                .HasForeignKey(d => d.DetalleSolicitudReabastecimientoId)
                .HasConstraintName("FK_MovimientoInventario_DetalleSolicitudReabastecimiento");

            entity.HasOne(d => d.DetalleVenta).WithMany(p => p.MovimientoInventario)
                .HasForeignKey(d => d.DetalleVentaId)
                .HasConstraintName("FK_MovimientoInventario_DetalleVenta");

            entity.HasOne(d => d.Producto).WithMany(p => p.MovimientoInventario)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoInventario_Producto");

            entity.HasOne(d => d.UsuarioSistema).WithMany(p => p.MovimientoInventario)
                .HasForeignKey(d => d.UsuarioSistemaId)
                .HasConstraintName("FK_MovimientoInventario_UsuarioSistema");
        });

        modelBuilder.Entity<MovimientoPuntos>(entity =>
        {
            entity.Property(e => e.MovimientoPuntosId).HasColumnName("MovimientoPuntosID");
            entity.Property(e => e.ClienteProgramaLealtadId).HasColumnName("ClienteProgramaLealtadID");
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.FechaMovimiento)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_MovimientoPuntos_FechaMovimiento");
            entity.Property(e => e.Puntos).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Referencia).HasMaxLength(80);
            entity.Property(e => e.TipoMovimiento).HasMaxLength(20);
            entity.Property(e => e.VentaId).HasColumnName("VentaID");

            entity.HasOne(d => d.ClienteProgramaLealtad).WithMany(p => p.MovimientoPuntos)
                .HasForeignKey(d => d.ClienteProgramaLealtadId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoPuntos_ClienteProgramaLealtad");

            entity.HasOne(d => d.Venta).WithMany(p => p.MovimientoPuntos)
                .HasForeignKey(d => d.VentaId)
                .HasConstraintName("FK_MovimientoPuntos_Venta");
        });

        modelBuilder.Entity<Municipio>(entity =>
        {
            entity.HasIndex(e => new { e.EstadoId, e.Nombre }, "UQ_Municipio_Estado_Nombre").IsUnique();

            entity.Property(e => e.MunicipioId).HasColumnName("MunicipioID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Municipio_Activo");
            entity.Property(e => e.ClaveMunicipio).HasMaxLength(20);
            entity.Property(e => e.EstadoId).HasColumnName("EstadoID");
            entity.Property(e => e.Nombre).HasMaxLength(120);

            entity.HasOne(d => d.Estado).WithMany(p => p.Municipio)
                .HasForeignKey(d => d.EstadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Municipio_Estado");
        });

        modelBuilder.Entity<NivelLealtad>(entity =>
        {
            entity.HasIndex(e => new { e.NivelLealtadId, e.ProgramaLealtadId }, "UQ_NivelLealtad_ID_Programa").IsUnique();

            entity.HasIndex(e => new { e.ProgramaLealtadId, e.Codigo }, "UQ_NivelLealtad_Programa_Codigo").IsUnique();

            entity.HasIndex(e => new { e.ProgramaLealtadId, e.Nombre }, "UQ_NivelLealtad_Programa_Nombre").IsUnique();

            entity.HasIndex(e => new { e.ProgramaLealtadId, e.UmbralPuntos }, "UQ_NivelLealtad_Programa_Umbral").IsUnique();

            entity.Property(e => e.NivelLealtadId).HasColumnName("NivelLealtadID");
            entity.Property(e => e.Codigo).HasMaxLength(30);
            entity.Property(e => e.DescuentoPorcentaje).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.EsActivo).HasDefaultValue(true, "DF_NivelLealtad_EsActivo");
            entity.Property(e => e.MultiplicadorPuntos)
                .HasDefaultValue(1.000m, "DF_NivelLealtad_MultiplicadorPuntos")
                .HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Nombre).HasMaxLength(80);
            entity.Property(e => e.ProgramaLealtadId).HasColumnName("ProgramaLealtadID");
            entity.Property(e => e.UmbralPuntos).HasColumnType("decimal(12, 3)");

            entity.HasOne(d => d.ProgramaLealtad).WithMany(p => p.NivelLealtad)
                .HasForeignKey(d => d.ProgramaLealtadId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_NivelLealtad_ProgramaLealtad");
        });

        modelBuilder.Entity<OrdenCompra>(entity =>
        {
            entity.HasIndex(e => e.NumeroOrden, "UQ_OrdenCompra_NumeroOrden").IsUnique();

            entity.Property(e => e.OrdenCompraId).HasColumnName("OrdenCompraID");
            entity.Property(e => e.AprobadorEmpleadoId).HasColumnName("AprobadorEmpleadoID");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("Borrador", "DF_OrdenCompra_Estado");
            entity.Property(e => e.FechaOrden)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_OrdenCompra_FechaOrden");
            entity.Property(e => e.Moneda)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("MXN", "DF_OrdenCompra_Moneda");
            entity.Property(e => e.NumeroOrden).HasMaxLength(30);
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.ProveedorId).HasColumnName("ProveedorID");
            entity.Property(e => e.SolicitanteEmpleadoId).HasColumnName("SolicitanteEmpleadoID");
            entity.Property(e => e.SucursalId).HasColumnName("SucursalID");

            entity.HasOne(d => d.AprobadorEmpleado).WithMany(p => p.OrdenCompraAprobadorEmpleado)
                .HasForeignKey(d => d.AprobadorEmpleadoId)
                .HasConstraintName("FK_OrdenCompra_AprobadorEmpleado");

            entity.HasOne(d => d.Proveedor).WithMany(p => p.OrdenCompra)
                .HasForeignKey(d => d.ProveedorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrdenCompra_Proveedor");

            entity.HasOne(d => d.SolicitanteEmpleado).WithMany(p => p.OrdenCompraSolicitanteEmpleado)
                .HasForeignKey(d => d.SolicitanteEmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrdenCompra_SolicitanteEmpleado");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.OrdenCompra)
                .HasForeignKey(d => d.SucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrdenCompra_Sucursal");
        });

        modelBuilder.Entity<PagoVenta>(entity =>
        {
            entity.Property(e => e.PagoVentaId).HasColumnName("PagoVentaID");
            entity.Property(e => e.EstadoPago)
                .HasMaxLength(20)
                .HasDefaultValue("APLICADO", "DF_PagoVenta_Estado");
            entity.Property(e => e.FechaHoraPago)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_PagoVenta_FechaHora");
            entity.Property(e => e.Importe).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.MetodoPagoId).HasColumnName("MetodoPagoID");
            entity.Property(e => e.ReferenciaTransaccion).HasMaxLength(100);
            entity.Property(e => e.TerminalPagoId).HasColumnName("TerminalPagoID");
            entity.Property(e => e.VentaId).HasColumnName("VentaID");

            entity.HasOne(d => d.MetodoPago).WithMany(p => p.PagoVenta)
                .HasForeignKey(d => d.MetodoPagoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PagoVenta_MetodoPago");

            entity.HasOne(d => d.TerminalPago).WithMany(p => p.PagoVenta)
                .HasForeignKey(d => d.TerminalPagoId)
                .HasConstraintName("FK_PagoVenta_TerminalPago");

            entity.HasOne(d => d.Venta).WithMany(p => p.PagoVenta)
                .HasForeignKey(d => d.VentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PagoVenta_Venta");
        });

        modelBuilder.Entity<Pais>(entity =>
        {
            entity.HasIndex(e => e.CodigoIso2, "UQ_Pais_CodigoISO2").IsUnique();

            entity.Property(e => e.PaisId).HasColumnName("PaisID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Pais_Activo");
            entity.Property(e => e.CodigoIso2)
                .HasMaxLength(2)
                .HasColumnName("CodigoISO2");
            entity.Property(e => e.CodigoIso3)
                .HasMaxLength(3)
                .HasColumnName("CodigoISO3");
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        modelBuilder.Entity<ParadaRuta>(entity =>
        {
            entity.HasIndex(e => new { e.RutaEntregaId, e.EntregaId }, "UQ_ParadaRuta_Ruta_Entrega").IsUnique();

            entity.HasIndex(e => new { e.RutaEntregaId, e.NumeroParada }, "UQ_ParadaRuta_Ruta_Numero").IsUnique();

            entity.Property(e => e.ParadaRutaId).HasColumnName("ParadaRutaID");
            entity.Property(e => e.EntregaId).HasColumnName("EntregaID");
            entity.Property(e => e.FechaHoraEstimadaLlegada).HasPrecision(0);
            entity.Property(e => e.FechaHoraLlegadaReal).HasPrecision(0);
            entity.Property(e => e.Observaciones).HasMaxLength(300);
            entity.Property(e => e.ResultadoParada)
                .HasMaxLength(20)
                .HasDefaultValue("Pendiente", "DF_ParadaRuta_Resultado");
            entity.Property(e => e.RutaEntregaId).HasColumnName("RutaEntregaID");

            entity.HasOne(d => d.Entrega).WithMany(p => p.ParadaRuta)
                .HasForeignKey(d => d.EntregaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ParadaRuta_Entrega");

            entity.HasOne(d => d.RutaEntrega).WithMany(p => p.ParadaRuta)
                .HasForeignKey(d => d.RutaEntregaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ParadaRuta_RutaEntrega");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasIndex(e => e.NumeroPedido, "UQ_Pedido_NumeroPedido").IsUnique();

            entity.Property(e => e.PedidoId).HasColumnName("PedidoID");
            entity.Property(e => e.CanalPedido)
                .HasMaxLength(20)
                .HasDefaultValue("Tienda", "DF_Pedido_CanalPedido");
            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.DescuentoTotal).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.DireccionId).HasColumnName("DireccionID");
            entity.Property(e => e.EstadoPedidoId).HasColumnName("EstadoPedidoID");
            entity.Property(e => e.FechaPedido)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Pedido_FechaPedido");
            entity.Property(e => e.FechaProgramadaEntrega).HasPrecision(0);
            entity.Property(e => e.ImpuestoTotal).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Moneda)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("MXN", "DF_Pedido_Moneda");
            entity.Property(e => e.NumeroPedido).HasMaxLength(30);
            entity.Property(e => e.Observaciones).HasMaxLength(500);
            entity.Property(e => e.Subtotal).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.SucursalId).HasColumnName("SucursalID");
            entity.Property(e => e.Total).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.VentaId).HasColumnName("VentaID");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Pedido)
                .HasForeignKey(d => d.ClienteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pedido_Cliente");

            entity.HasOne(d => d.Direccion).WithMany(p => p.Pedido)
                .HasForeignKey(d => d.DireccionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pedido_Direccion");

            entity.HasOne(d => d.EstadoPedido).WithMany(p => p.Pedido)
                .HasForeignKey(d => d.EstadoPedidoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pedido_EstadoPedido");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Pedido)
                .HasForeignKey(d => d.SucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Pedido_Sucursal");

            entity.HasOne(d => d.Venta).WithMany(p => p.Pedido)
                .HasForeignKey(d => d.VentaId)
                .HasConstraintName("FK_Pedido_Venta");
        });

        modelBuilder.Entity<PermisoSistema>(entity =>
        {
            entity.HasIndex(e => e.CodigoPermiso, "UQ_PermisoSistema_CodigoPermiso").IsUnique();

            entity.Property(e => e.PermisoSistemaId).HasColumnName("PermisoSistemaID");
            entity.Property(e => e.Accion).HasMaxLength(50);
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_PermisoSistema_Activo");
            entity.Property(e => e.CodigoPermiso).HasMaxLength(100);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Modulo).HasMaxLength(100);
            entity.Property(e => e.NombrePermiso).HasMaxLength(150);
            entity.Property(e => e.Recurso).HasMaxLength(100);
        });

        modelBuilder.Entity<PrecioProducto>(entity =>
        {
            entity.HasIndex(e => new { e.ListaPrecioId, e.ProductoId, e.VigenciaInicio }, "UQ_PrecioProducto_ListaProductoInicio").IsUnique();

            entity.Property(e => e.PrecioProductoId).HasColumnName("PrecioProductoID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_PrecioProducto_Activo");
            entity.Property(e => e.FechaActualizacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_PrecioProducto_FechaActualizacion");
            entity.Property(e => e.ListaPrecioId).HasColumnName("ListaPrecioID");
            entity.Property(e => e.Precio).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.PrecioAnterior).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.VigenciaFin).HasPrecision(0);
            entity.Property(e => e.VigenciaInicio).HasPrecision(0);

            entity.HasOne(d => d.ListaPrecio).WithMany(p => p.PrecioProducto)
                .HasForeignKey(d => d.ListaPrecioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PrecioProducto_ListaPrecio");

            entity.HasOne(d => d.Producto).WithMany(p => p.PrecioProducto)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PrecioProducto_Producto");
        });

        modelBuilder.Entity<PresentacionProducto>(entity =>
        {
            entity.HasIndex(e => new { e.ProductoId, e.CodigoPresentacion }, "UQ_PresentacionProducto_Producto_Codigo").IsUnique();

            entity.HasIndex(e => new { e.ProductoId, e.Nombre }, "UQ_PresentacionProducto_Producto_Nombre").IsUnique();

            entity.Property(e => e.PresentacionProductoId).HasColumnName("PresentacionProductoID");
            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_PresentacionProducto_Activa");
            entity.Property(e => e.CodigoPresentacion).HasMaxLength(40);
            entity.Property(e => e.FactorConversion).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Nombre).HasMaxLength(120);
            entity.Property(e => e.PermiteVenta).HasDefaultValue(true, "DF_PresentacionProducto_PermiteVenta");
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.UnidadMedidaId).HasColumnName("UnidadMedidaID");

            entity.HasOne(d => d.Producto).WithMany(p => p.PresentacionProducto)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PresentacionProducto_Producto");

            entity.HasOne(d => d.UnidadMedida).WithMany(p => p.PresentacionProducto)
                .HasForeignKey(d => d.UnidadMedidaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PresentacionProducto_UnidadMedida");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasIndex(e => e.Sku, "UQ_Producto_SKU").IsUnique();

            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.ControlaInventario).HasDefaultValue(true, "DF_Producto_ControlaInventario");
            entity.Property(e => e.Descripcion).HasMaxLength(1000);
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("Activo", "DF_Producto_Estado");
            entity.Property(e => e.FechaAlta)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Producto_FechaAlta");
            entity.Property(e => e.MarcaId).HasColumnName("MarcaID");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.Sku)
                .HasMaxLength(40)
                .HasColumnName("SKU");
            entity.Property(e => e.SubcategoriaProductoId).HasColumnName("SubcategoriaProductoID");
            entity.Property(e => e.UnidadMedidaId).HasColumnName("UnidadMedidaID");
            entity.Property(e => e.UsuarioAltaId).HasColumnName("UsuarioAltaID");

            entity.HasOne(d => d.Marca).WithMany(p => p.Producto)
                .HasForeignKey(d => d.MarcaId)
                .HasConstraintName("FK_Producto_Marca");

            entity.HasOne(d => d.SubcategoriaProducto).WithMany(p => p.Producto)
                .HasForeignKey(d => d.SubcategoriaProductoId)
                .HasConstraintName("FK_Producto_SubcategoriaProducto");

            entity.HasOne(d => d.UnidadMedida).WithMany(p => p.Producto)
                .HasForeignKey(d => d.UnidadMedidaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Producto_UnidadMedida");

            entity.HasOne(d => d.UsuarioAlta).WithMany(p => p.Producto)
                .HasForeignKey(d => d.UsuarioAltaId)
                .HasConstraintName("FK_Producto_UsuarioSistema_Alta");
        });

        modelBuilder.Entity<ProductoCategoria>(entity =>
        {
            entity.HasKey(e => new { e.ProductoId, e.CategoriaProductoId });

            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.CategoriaProductoId).HasColumnName("CategoriaProductoID");
            entity.Property(e => e.FechaAsignacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_ProductoCategoria_FechaAsignacion");

            entity.HasOne(d => d.CategoriaProducto).WithMany(p => p.ProductoCategoria)
                .HasForeignKey(d => d.CategoriaProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoCategoria_CategoriaProducto");

            entity.HasOne(d => d.Producto).WithMany(p => p.ProductoCategoria)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoCategoria_Producto");
        });

        modelBuilder.Entity<ProductoImpuesto>(entity =>
        {
            entity.HasKey(e => new { e.ProductoId, e.ImpuestoId, e.FechaInicioVigencia });

            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.ImpuestoId).HasColumnName("ImpuestoID");

            entity.HasOne(d => d.Impuesto).WithMany(p => p.ProductoImpuesto)
                .HasForeignKey(d => d.ImpuestoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoImpuesto_Impuesto");

            entity.HasOne(d => d.Producto).WithMany(p => p.ProductoImpuesto)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoImpuesto_Producto");
        });

        modelBuilder.Entity<ProductoPromocion>(entity =>
        {
            entity.HasKey(e => new { e.PromocionId, e.ProductoId });

            entity.Property(e => e.PromocionId).HasColumnName("PromocionID");
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.DescuentoEspecifico).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.FechaAlta)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_ProductoPromocion_FechaAlta");

            entity.HasOne(d => d.Producto).WithMany(p => p.ProductoPromocion)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoPromocion_Producto");

            entity.HasOne(d => d.Promocion).WithMany(p => p.ProductoPromocion)
                .HasForeignKey(d => d.PromocionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoPromocion_Promocion");
        });

        modelBuilder.Entity<ProductoProveedor>(entity =>
        {
            entity.HasIndex(e => new { e.ProductoProveedorId, e.ProductoId }, "UQ_ProductoProveedor_IDProducto").IsUnique();

            entity.HasIndex(e => new { e.ProveedorId, e.ProductoId }, "UQ_ProductoProveedor_ProveedorProducto").IsUnique();

            entity.Property(e => e.ProductoProveedorId).HasColumnName("ProductoProveedorID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_ProductoProveedor_Activo");
            entity.Property(e => e.CantidadMinimaCompra)
                .HasDefaultValue(1m, "DF_ProductoProveedor_CantidadMinimaCompra")
                .HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CodigoProductoProveedor).HasMaxLength(60);
            entity.Property(e => e.CostoUnitario).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.FechaVigenciaDesde).HasDefaultValueSql("(CONVERT([date],sysutcdatetime()))", "DF_ProductoProveedor_FechaVigenciaDesde");
            entity.Property(e => e.Moneda)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasDefaultValue("MXN", "DF_ProductoProveedor_Moneda");
            entity.Property(e => e.ProductoId).HasColumnName("ProductoID");
            entity.Property(e => e.ProveedorId).HasColumnName("ProveedorID");

            entity.HasOne(d => d.Producto).WithMany(p => p.ProductoProveedor)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoProveedor_Producto");

            entity.HasOne(d => d.Proveedor).WithMany(p => p.ProductoProveedor)
                .HasForeignKey(d => d.ProveedorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoProveedor_Proveedor");
        });

        modelBuilder.Entity<ProgramaLealtad>(entity =>
        {
            entity.HasIndex(e => e.Codigo, "UQ_ProgramaLealtad_Codigo").IsUnique();

            entity.HasIndex(e => e.Nombre, "UQ_ProgramaLealtad_Nombre").IsUnique();

            entity.Property(e => e.ProgramaLealtadId).HasColumnName("ProgramaLealtadID");
            entity.Property(e => e.Codigo).HasMaxLength(30);
            entity.Property(e => e.Descripcion).HasMaxLength(300);
            entity.Property(e => e.EsActivo).HasDefaultValue(true, "DF_ProgramaLealtad_EsActivo");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.PuntosPorPeso)
                .HasDefaultValue(1.000m, "DF_ProgramaLealtad_PuntosPorPeso")
                .HasColumnType("decimal(12, 3)");
            entity.Property(e => e.ValorPesoPorPunto)
                .HasDefaultValue(0.010m, "DF_ProgramaLealtad_ValorPesoPorPunto")
                .HasColumnType("decimal(12, 3)");
        });

        modelBuilder.Entity<Promocion>(entity =>
        {
            entity.HasIndex(e => e.CodigoPromocion, "UQ_Promocion_Codigo").IsUnique();

            entity.Property(e => e.PromocionId).HasColumnName("PromocionID");
            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_Promocion_Activa");
            entity.Property(e => e.CampanaPromocionalId).HasColumnName("CampanaPromocionalID");
            entity.Property(e => e.CodigoPromocion).HasMaxLength(30);
            entity.Property(e => e.CompraMinima).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.DescuentoMaximo).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.FechaFin).HasPrecision(0);
            entity.Property(e => e.FechaInicio).HasPrecision(0);
            entity.Property(e => e.Nombre).HasMaxLength(120);
            entity.Property(e => e.ReglaDescuentoId).HasColumnName("ReglaDescuentoID");
            entity.Property(e => e.TipoDescuento).HasMaxLength(20);
            entity.Property(e => e.ValorDescuento).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.CampanaPromocional).WithMany(p => p.Promocion)
                .HasForeignKey(d => d.CampanaPromocionalId)
                .HasConstraintName("FK_Promocion_CampanaPromocional");

            entity.HasOne(d => d.ReglaDescuento).WithMany(p => p.Promocion)
                .HasForeignKey(d => d.ReglaDescuentoId)
                .HasConstraintName("FK_Promocion_ReglaDescuento");
        });

        modelBuilder.Entity<PromocionReglaDescuento>(entity =>
        {
            entity.HasIndex(e => new { e.PromocionId, e.ReglaDescuentoId }, "UQ_PromocionReglaDescuento_PromocionRegla").IsUnique();

            entity.Property(e => e.PromocionReglaDescuentoId).HasColumnName("PromocionReglaDescuentoID");
            entity.Property(e => e.Prioridad).HasDefaultValue((byte)1, "DF_PromocionReglaDescuento_Prioridad");
            entity.Property(e => e.PromocionId).HasColumnName("PromocionID");
            entity.Property(e => e.ReglaDescuentoId).HasColumnName("ReglaDescuentoID");

            entity.HasOne(d => d.Promocion).WithMany(p => p.PromocionReglaDescuento)
                .HasForeignKey(d => d.PromocionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionReglaDescuento_Promocion");

            entity.HasOne(d => d.ReglaDescuento).WithMany(p => p.PromocionReglaDescuento)
                .HasForeignKey(d => d.ReglaDescuentoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionReglaDescuento_ReglaDescuento");
        });

        modelBuilder.Entity<Proveedor>(entity =>
        {
            entity.HasIndex(e => e.Rfc, "UQ_Proveedor_RFC").IsUnique();

            entity.Property(e => e.ProveedorId).HasColumnName("ProveedorID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Proveedor_Activo");
            entity.Property(e => e.CorreoFacturacion).HasMaxLength(254);
            entity.Property(e => e.FechaActualizacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Proveedor_FechaActualizacion");
            entity.Property(e => e.FechaAlta)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Proveedor_FechaAlta");
            entity.Property(e => e.NombreComercial).HasMaxLength(200);
            entity.Property(e => e.PaisOrigen)
                .HasMaxLength(100)
                .HasDefaultValue("Mexico", "DF_Proveedor_PaisOrigen");
            entity.Property(e => e.RazonSocial).HasMaxLength(200);
            entity.Property(e => e.RegimenFiscal).HasMaxLength(100);
            entity.Property(e => e.Rfc)
                .HasMaxLength(13)
                .HasColumnName("RFC");
            entity.Property(e => e.Telefono).HasMaxLength(30);
        });

        modelBuilder.Entity<Puesto>(entity =>
        {
            entity.HasIndex(e => new { e.DepartamentoId, e.CodigoPuesto }, "UQ_Puesto_Departamento_Codigo").IsUnique();

            entity.HasIndex(e => new { e.PuestoId, e.DepartamentoId }, "UQ_Puesto_ID_Departamento").IsUnique();

            entity.Property(e => e.PuestoId).HasColumnName("PuestoID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Puesto_Activo");
            entity.Property(e => e.CodigoPuesto).HasMaxLength(30);
            entity.Property(e => e.DepartamentoId).HasColumnName("DepartamentoID");
            entity.Property(e => e.Nombre).HasMaxLength(120);
            entity.Property(e => e.SalarioMaximo).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.SalarioMinimo).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.Departamento).WithMany(p => p.Puesto)
                .HasForeignKey(d => d.DepartamentoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Puesto_Departamento");
        });

        modelBuilder.Entity<RecepcionCompra>(entity =>
        {
            entity.HasIndex(e => new { e.OrdenCompraId, e.NumeroRecepcion }, "UQ_RecepcionCompra_OrdenNumero").IsUnique();

            entity.Property(e => e.RecepcionCompraId).HasColumnName("RecepcionCompraID");
            entity.Property(e => e.AlmacenId).HasColumnName("AlmacenID");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("Recibida", "DF_RecepcionCompra_Estado");
            entity.Property(e => e.FechaRecepcion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_RecepcionCompra_FechaRecepcion");
            entity.Property(e => e.NumeroRecepcion).HasMaxLength(40);
            entity.Property(e => e.NumeroRemisionProveedor).HasMaxLength(60);
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.OrdenCompraId).HasColumnName("OrdenCompraID");
            entity.Property(e => e.RecibidoPorEmpleadoId).HasColumnName("RecibidoPorEmpleadoID");

            entity.HasOne(d => d.Almacen).WithMany(p => p.RecepcionCompra)
                .HasForeignKey(d => d.AlmacenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecepcionCompra_Almacen");

            entity.HasOne(d => d.OrdenCompra).WithMany(p => p.RecepcionCompra)
                .HasForeignKey(d => d.OrdenCompraId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecepcionCompra_OrdenCompra");

            entity.HasOne(d => d.RecibidoPorEmpleado).WithMany(p => p.RecepcionCompra)
                .HasForeignKey(d => d.RecibidoPorEmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RecepcionCompra_RecibidoPorEmpleado");
        });

        modelBuilder.Entity<Reembolso>(entity =>
        {
            entity.HasIndex(e => e.NumeroReembolso, "UQ_Reembolso_NumeroReembolso").IsUnique();

            entity.Property(e => e.ReembolsoId).HasColumnName("ReembolsoID");
            entity.Property(e => e.DevolucionId).HasColumnName("DevolucionID");
            entity.Property(e => e.EstadoReembolso)
                .HasMaxLength(20)
                .HasDefaultValue("Pendiente", "DF_Reembolso_Estado");
            entity.Property(e => e.FechaProcesamiento).HasPrecision(0);
            entity.Property(e => e.FechaSolicitud)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Reembolso_FechaSolicitud");
            entity.Property(e => e.Importe).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.MetodoReembolsoId).HasColumnName("MetodoReembolsoID");
            entity.Property(e => e.NumeroReembolso).HasMaxLength(30);
            entity.Property(e => e.PagoVentaId).HasColumnName("PagoVentaID");
            entity.Property(e => e.ReferenciaTransaccion).HasMaxLength(100);

            entity.HasOne(d => d.Devolucion).WithMany(p => p.Reembolso)
                .HasForeignKey(d => d.DevolucionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reembolso_Devolucion");

            entity.HasOne(d => d.MetodoReembolso).WithMany(p => p.Reembolso)
                .HasForeignKey(d => d.MetodoReembolsoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reembolso_MetodoReembolso");

            entity.HasOne(d => d.PagoVenta).WithMany(p => p.Reembolso)
                .HasForeignKey(d => d.PagoVentaId)
                .HasConstraintName("FK_Reembolso_PagoVenta");
        });

        modelBuilder.Entity<Region>(entity =>
        {
            entity.HasIndex(e => new { e.EmpresaId, e.CodigoRegion }, "UQ_Region_Empresa_Codigo").IsUnique();

            entity.Property(e => e.RegionId).HasColumnName("RegionID");
            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_Region_Activa");
            entity.Property(e => e.CodigoRegion).HasMaxLength(20);
            entity.Property(e => e.EmpresaId).HasColumnName("EmpresaID");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Responsable).HasMaxLength(160);

            entity.HasOne(d => d.Empresa).WithMany(p => p.Region)
                .HasForeignKey(d => d.EmpresaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Region_Empresa");
        });

        modelBuilder.Entity<ReglaDescuento>(entity =>
        {
            entity.HasIndex(e => e.CodigoRegla, "UQ_ReglaDescuento_Codigo").IsUnique();

            entity.Property(e => e.ReglaDescuentoId).HasColumnName("ReglaDescuentoID");
            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_ReglaDescuento_Activa");
            entity.Property(e => e.CodigoRegla).HasMaxLength(30);
            entity.Property(e => e.CompraMinima).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.DescuentoMaximo).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Nombre).HasMaxLength(120);
            entity.Property(e => e.TipoRegla).HasMaxLength(15);
            entity.Property(e => e.ValorDescuento).HasColumnType("decimal(12, 2)");
        });

        modelBuilder.Entity<Repartidor>(entity =>
        {
            entity.HasIndex(e => e.CodigoRepartidor, "UQ_Repartidor_Codigo").IsUnique();

            entity.HasIndex(e => e.EmpleadoId, "UQ_Repartidor_Empleado").IsUnique();

            entity.Property(e => e.RepartidorId).HasColumnName("RepartidorID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Repartidor_Activo");
            entity.Property(e => e.CodigoRepartidor).HasMaxLength(20);
            entity.Property(e => e.EmpleadoId).HasColumnName("EmpleadoID");
            entity.Property(e => e.NumeroLicencia).HasMaxLength(30);
            entity.Property(e => e.TelefonoContacto).HasMaxLength(20);

            entity.HasOne(d => d.Empleado).WithOne(p => p.Repartidor)
                .HasForeignKey<Repartidor>(d => d.EmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Repartidor_Empleado");
        });

        modelBuilder.Entity<RolPermiso>(entity =>
        {
            entity.HasKey(e => new { e.RolSistemaId, e.PermisoSistemaId });

            entity.Property(e => e.RolSistemaId).HasColumnName("RolSistemaID");
            entity.Property(e => e.PermisoSistemaId).HasColumnName("PermisoSistemaID");
            entity.Property(e => e.AsignadoPorUsuarioSistemaId).HasColumnName("AsignadoPorUsuarioSistemaID");
            entity.Property(e => e.FechaAsignacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_RolPermiso_FechaAsignacion");

            entity.HasOne(d => d.AsignadoPorUsuarioSistema).WithMany(p => p.RolPermiso)
                .HasForeignKey(d => d.AsignadoPorUsuarioSistemaId)
                .HasConstraintName("FK_RolPermiso_AsignadoPorUsuarioSistema");

            entity.HasOne(d => d.PermisoSistema).WithMany(p => p.RolPermiso)
                .HasForeignKey(d => d.PermisoSistemaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolPermiso_PermisoSistema");

            entity.HasOne(d => d.RolSistema).WithMany(p => p.RolPermiso)
                .HasForeignKey(d => d.RolSistemaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RolPermiso_RolSistema");
        });

        modelBuilder.Entity<RolSistema>(entity =>
        {
            entity.HasIndex(e => e.CodigoRol, "UQ_RolSistema_CodigoRol").IsUnique();

            entity.HasIndex(e => e.NombreRol, "UQ_RolSistema_NombreRol").IsUnique();

            entity.Property(e => e.RolSistemaId).HasColumnName("RolSistemaID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_RolSistema_Activo");
            entity.Property(e => e.CodigoRol).HasMaxLength(50);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_RolSistema_FechaCreacion");
            entity.Property(e => e.NombreRol).HasMaxLength(120);
        });

        modelBuilder.Entity<RutaEntrega>(entity =>
        {
            entity.HasIndex(e => e.NumeroRuta, "UQ_RutaEntrega_NumeroRuta").IsUnique();

            entity.Property(e => e.RutaEntregaId).HasColumnName("RutaEntregaID");
            entity.Property(e => e.EstadoRuta)
                .HasMaxLength(20)
                .HasDefaultValue("Planificada", "DF_RutaEntrega_EstadoRuta");
            entity.Property(e => e.HoraFinProgramada).HasPrecision(0);
            entity.Property(e => e.HoraInicioProgramada).HasPrecision(0);
            entity.Property(e => e.KilometrosEstimados).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.NumeroRuta).HasMaxLength(30);
            entity.Property(e => e.Observaciones).HasMaxLength(500);
            entity.Property(e => e.RepartidorId).HasColumnName("RepartidorID");
            entity.Property(e => e.SucursalId).HasColumnName("SucursalID");
            entity.Property(e => e.VehiculoId).HasColumnName("VehiculoID");

            entity.HasOne(d => d.Repartidor).WithMany(p => p.RutaEntrega)
                .HasForeignKey(d => d.RepartidorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RutaEntrega_Repartidor");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.RutaEntrega)
                .HasForeignKey(d => d.SucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RutaEntrega_Sucursal");

            entity.HasOne(d => d.Vehiculo).WithMany(p => p.RutaEntrega)
                .HasForeignKey(d => d.VehiculoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RutaEntrega_Vehiculo");
        });

        modelBuilder.Entity<SeguimientoEntrega>(entity =>
        {
            entity.Property(e => e.SeguimientoEntregaId).HasColumnName("SeguimientoEntregaID");
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.EntregaId).HasColumnName("EntregaID");
            entity.Property(e => e.EstadoPedidoId).HasColumnName("EstadoPedidoID");
            entity.Property(e => e.FechaEvento)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_SeguimientoEntrega_FechaEvento");
            entity.Property(e => e.Latitud).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.Longitud).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.RepartidorId).HasColumnName("RepartidorID");
            entity.Property(e => e.UsuarioSistemaId).HasColumnName("UsuarioSistemaID");

            entity.HasOne(d => d.Entrega).WithMany(p => p.SeguimientoEntrega)
                .HasForeignKey(d => d.EntregaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SeguimientoEntrega_Entrega");

            entity.HasOne(d => d.EstadoPedido).WithMany(p => p.SeguimientoEntrega)
                .HasForeignKey(d => d.EstadoPedidoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SeguimientoEntrega_EstadoPedido");

            entity.HasOne(d => d.Repartidor).WithMany(p => p.SeguimientoEntrega)
                .HasForeignKey(d => d.RepartidorId)
                .HasConstraintName("FK_SeguimientoEntrega_Repartidor");

            entity.HasOne(d => d.UsuarioSistema).WithMany(p => p.SeguimientoEntrega)
                .HasForeignKey(d => d.UsuarioSistemaId)
                .HasConstraintName("FK_SeguimientoEntrega_Usuario");
        });

        modelBuilder.Entity<SolicitudReabastecimiento>(entity =>
        {
            entity.HasIndex(e => e.Folio, "UQ_SolicitudReabastecimiento_Folio").IsUnique();

            entity.Property(e => e.SolicitudReabastecimientoId).HasColumnName("SolicitudReabastecimientoID");
            entity.Property(e => e.AlmacenId).HasColumnName("AlmacenID");
            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("PENDIENTE", "DF_SolicitudReabastecimiento_Estado");
            entity.Property(e => e.FechaSolicitud)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_SolicitudReabastecimiento_Fecha");
            entity.Property(e => e.Folio).HasMaxLength(30);
            entity.Property(e => e.Observaciones).HasMaxLength(1000);
            entity.Property(e => e.Prioridad)
                .HasMaxLength(15)
                .HasDefaultValue("NORMAL", "DF_SolicitudReabastecimiento_Prioridad");
            entity.Property(e => e.SolicitadoPorEmpleadoId).HasColumnName("SolicitadoPorEmpleadoID");
            entity.Property(e => e.UsuarioSistemaId).HasColumnName("UsuarioSistemaID");

            entity.HasOne(d => d.Almacen).WithMany(p => p.SolicitudReabastecimiento)
                .HasForeignKey(d => d.AlmacenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SolicitudReabastecimiento_Almacen");

            entity.HasOne(d => d.SolicitadoPorEmpleado).WithMany(p => p.SolicitudReabastecimiento)
                .HasForeignKey(d => d.SolicitadoPorEmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SolicitudReabastecimiento_Empleado");

            entity.HasOne(d => d.UsuarioSistema).WithMany(p => p.SolicitudReabastecimiento)
                .HasForeignKey(d => d.UsuarioSistemaId)
                .HasConstraintName("FK_SolicitudReabastecimiento_UsuarioSistema");
        });

        modelBuilder.Entity<SubcategoriaProducto>(entity =>
        {
            entity.HasIndex(e => new { e.CategoriaProductoId, e.Nombre }, "UQ_SubcategoriaProducto_Categoria_Nombre").IsUnique();

            entity.HasIndex(e => e.CodigoSubcategoria, "UQ_SubcategoriaProducto_Codigo").IsUnique();

            entity.Property(e => e.SubcategoriaProductoId).HasColumnName("SubcategoriaProductoID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_SubcategoriaProducto_Activo");
            entity.Property(e => e.CategoriaProductoId).HasColumnName("CategoriaProductoID");
            entity.Property(e => e.CodigoSubcategoria).HasMaxLength(30);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Nombre).HasMaxLength(120);

            entity.HasOne(d => d.CategoriaProducto).WithMany(p => p.SubcategoriaProducto)
                .HasForeignKey(d => d.CategoriaProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SubcategoriaProducto_CategoriaProducto");
        });

        modelBuilder.Entity<Sucursal>(entity =>
        {
            entity.HasIndex(e => new { e.EmpresaId, e.CodigoSucursal }, "UQ_Sucursal_Empresa_Codigo").IsUnique();

            entity.Property(e => e.SucursalId).HasColumnName("SucursalID");
            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_Sucursal_Activa");
            entity.Property(e => e.CodigoSucursal).HasMaxLength(30);
            entity.Property(e => e.DireccionId).HasColumnName("DireccionID");
            entity.Property(e => e.EmpresaId).HasColumnName("EmpresaID");
            entity.Property(e => e.FechaAlta)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Sucursal_FechaAlta");
            entity.Property(e => e.Nombre).HasMaxLength(160);
            entity.Property(e => e.Telefono).HasMaxLength(30);
            entity.Property(e => e.TipoSucursalId).HasColumnName("TipoSucursalID");
            entity.Property(e => e.ZonaOperativaId).HasColumnName("ZonaOperativaID");

            entity.HasOne(d => d.Direccion).WithMany(p => p.Sucursal)
                .HasForeignKey(d => d.DireccionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sucursal_Direccion");

            entity.HasOne(d => d.Empresa).WithMany(p => p.Sucursal)
                .HasForeignKey(d => d.EmpresaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sucursal_Empresa");

            entity.HasOne(d => d.TipoSucursal).WithMany(p => p.Sucursal)
                .HasForeignKey(d => d.TipoSucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sucursal_TipoSucursal");

            entity.HasOne(d => d.ZonaOperativa).WithMany(p => p.Sucursal)
                .HasForeignKey(d => d.ZonaOperativaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sucursal_ZonaOperativa");
        });

        modelBuilder.Entity<TerminalPago>(entity =>
        {
            entity.HasIndex(e => new { e.CajaId, e.NumeroTerminal }, "UQ_TerminalPago_Caja_Numero").IsUnique();

            entity.Property(e => e.TerminalPagoId).HasColumnName("TerminalPagoID");
            entity.Property(e => e.CajaId).HasColumnName("CajaID");
            entity.Property(e => e.EstadoTerminal)
                .HasMaxLength(20)
                .HasDefaultValue("ACTIVA", "DF_TerminalPago_Estado");
            entity.Property(e => e.FechaAlta)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_TerminalPago_FechaAlta");
            entity.Property(e => e.FechaBaja).HasPrecision(0);
            entity.Property(e => e.NumeroSerie).HasMaxLength(80);
            entity.Property(e => e.NumeroTerminal).HasMaxLength(30);
            entity.Property(e => e.ProveedorTerminal).HasMaxLength(80);

            entity.HasOne(d => d.Caja).WithMany(p => p.TerminalPago)
                .HasForeignKey(d => d.CajaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TerminalPago_Caja");
        });

        modelBuilder.Entity<TipoAlmacen>(entity =>
        {
            entity.HasIndex(e => e.CodigoTipoAlmacen, "UQ_TipoAlmacen_Codigo").IsUnique();

            entity.HasIndex(e => e.NombreTipoAlmacen, "UQ_TipoAlmacen_Nombre").IsUnique();

            entity.Property(e => e.TipoAlmacenId).HasColumnName("TipoAlmacenID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_TipoAlmacen_Activo");
            entity.Property(e => e.CodigoTipoAlmacen).HasMaxLength(50);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.NombreTipoAlmacen).HasMaxLength(120);
        });

        modelBuilder.Entity<TipoCliente>(entity =>
        {
            entity.HasIndex(e => e.Codigo, "UQ_TipoCliente_Codigo").IsUnique();

            entity.HasIndex(e => e.Nombre, "UQ_TipoCliente_Nombre").IsUnique();

            entity.Property(e => e.TipoClienteId).HasColumnName("TipoClienteID");
            entity.Property(e => e.Codigo).HasMaxLength(30);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.EsActivo).HasDefaultValue(true, "DF_TipoCliente_EsActivo");
            entity.Property(e => e.Nombre).HasMaxLength(80);
        });

        modelBuilder.Entity<TipoDevolucion>(entity =>
        {
            entity.HasIndex(e => e.CodigoTipo, "UQ_TipoDevolucion_CodigoTipo").IsUnique();

            entity.HasIndex(e => e.Nombre, "UQ_TipoDevolucion_Nombre").IsUnique();

            entity.Property(e => e.TipoDevolucionId).HasColumnName("TipoDevolucionID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_TipoDevolucion_Activo");
            entity.Property(e => e.CodigoTipo).HasMaxLength(20);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.Nombre).HasMaxLength(80);
        });

        modelBuilder.Entity<TipoDireccion>(entity =>
        {
            entity.HasIndex(e => e.CodigoTipoDireccion, "UQ_TipoDireccion_Codigo").IsUnique();

            entity.HasIndex(e => e.Nombre, "UQ_TipoDireccion_Nombre").IsUnique();

            entity.Property(e => e.TipoDireccionId).HasColumnName("TipoDireccionID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_TipoDireccion_Activo");
            entity.Property(e => e.AplicaAcliente)
                .HasDefaultValue(true, "DF_TipoDireccion_AplicaACliente")
                .HasColumnName("AplicaACliente");
            entity.Property(e => e.AplicaAempleado)
                .HasDefaultValue(true, "DF_TipoDireccion_AplicaAEmpleado")
                .HasColumnName("AplicaAEmpleado");
            entity.Property(e => e.CodigoTipoDireccion).HasMaxLength(30);
            entity.Property(e => e.Nombre).HasMaxLength(80);
        });

        modelBuilder.Entity<TipoIncidencia>(entity =>
        {
            entity.HasIndex(e => e.CodigoTipoIncidencia, "UQ_TipoIncidencia_Codigo").IsUnique();

            entity.HasIndex(e => e.NombreTipoIncidencia, "UQ_TipoIncidencia_Nombre").IsUnique();

            entity.Property(e => e.TipoIncidenciaId).HasColumnName("TipoIncidenciaID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_TipoIncidencia_Activo");
            entity.Property(e => e.CodigoTipoIncidencia).HasMaxLength(50);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.NombreTipoIncidencia).HasMaxLength(120);
            entity.Property(e => e.PrioridadPredeterminada).HasDefaultValue((byte)3, "DF_TipoIncidencia_Prioridad");
        });

        modelBuilder.Entity<TipoSucursal>(entity =>
        {
            entity.HasIndex(e => e.CodigoTipo, "UQ_TipoSucursal_CodigoTipo").IsUnique();

            entity.HasIndex(e => e.Nombre, "UQ_TipoSucursal_Nombre").IsUnique();

            entity.Property(e => e.TipoSucursalId).HasColumnName("TipoSucursalID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_TipoSucursal_Activo");
            entity.Property(e => e.CodigoTipo).HasMaxLength(20);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.Nombre).HasMaxLength(80);
        });

        modelBuilder.Entity<TipoVehiculo>(entity =>
        {
            entity.HasIndex(e => e.CodigoTipoVehiculo, "UQ_TipoVehiculo_Codigo").IsUnique();

            entity.HasIndex(e => e.NombreTipoVehiculo, "UQ_TipoVehiculo_Nombre").IsUnique();

            entity.Property(e => e.TipoVehiculoId).HasColumnName("TipoVehiculoID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_TipoVehiculo_Activo");
            entity.Property(e => e.CapacidadCargaKg).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CapacidadVolumenM3).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.CodigoTipoVehiculo).HasMaxLength(50);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.NombreTipoVehiculo).HasMaxLength(120);
        });

        modelBuilder.Entity<TurnoCaja>(entity =>
        {
            entity.Property(e => e.TurnoCajaId).HasColumnName("TurnoCajaID");
            entity.Property(e => e.CajaId).HasColumnName("CajaID");
            entity.Property(e => e.EfectivoContadoCierre).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.EmpleadoAperturaId).HasColumnName("EmpleadoAperturaID");
            entity.Property(e => e.EmpleadoCierreId).HasColumnName("EmpleadoCierreID");
            entity.Property(e => e.EstadoTurno)
                .HasMaxLength(15)
                .HasDefaultValue("ABIERTO", "DF_TurnoCaja_Estado");
            entity.Property(e => e.FechaHoraApertura)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_TurnoCaja_Apertura");
            entity.Property(e => e.FechaHoraCierre).HasPrecision(0);
            entity.Property(e => e.FondoInicial).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Observaciones).HasMaxLength(500);

            entity.HasOne(d => d.Caja).WithMany(p => p.TurnoCaja)
                .HasForeignKey(d => d.CajaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TurnoCaja_Caja");

            entity.HasOne(d => d.EmpleadoApertura).WithMany(p => p.TurnoCajaEmpleadoApertura)
                .HasForeignKey(d => d.EmpleadoAperturaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TurnoCaja_EmpleadoApertura");

            entity.HasOne(d => d.EmpleadoCierre).WithMany(p => p.TurnoCajaEmpleadoCierre)
                .HasForeignKey(d => d.EmpleadoCierreId)
                .HasConstraintName("FK_TurnoCaja_EmpleadoCierre");
        });

        modelBuilder.Entity<UnidadMedida>(entity =>
        {
            entity.HasIndex(e => e.Abreviatura, "UQ_UnidadMedida_Abreviatura").IsUnique();

            entity.HasIndex(e => e.CodigoUnidad, "UQ_UnidadMedida_Codigo").IsUnique();

            entity.Property(e => e.UnidadMedidaId).HasColumnName("UnidadMedidaID");
            entity.Property(e => e.Abreviatura).HasMaxLength(12);
            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_UnidadMedida_Activa");
            entity.Property(e => e.CodigoUnidad).HasMaxLength(20);
            entity.Property(e => e.FactorConversionBase)
                .HasDefaultValue(1m, "DF_UnidadMedida_FactorConversionBase")
                .HasColumnType("decimal(18, 6)");
            entity.Property(e => e.Nombre).HasMaxLength(80);
            entity.Property(e => e.TipoMagnitud).HasMaxLength(20);
        });

        modelBuilder.Entity<UsuarioRol>(entity =>
        {
            entity.HasKey(e => new { e.UsuarioSistemaId, e.RolSistemaId, e.FechaAsignacion });

            entity.Property(e => e.UsuarioSistemaId).HasColumnName("UsuarioSistemaID");
            entity.Property(e => e.RolSistemaId).HasColumnName("RolSistemaID");
            entity.Property(e => e.FechaAsignacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_UsuarioRol_FechaAsignacion");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_UsuarioRol_Activo");
            entity.Property(e => e.AsignadoPorUsuarioSistemaId).HasColumnName("AsignadoPorUsuarioSistemaID");
            entity.Property(e => e.FechaFin).HasPrecision(0);

            entity.HasOne(d => d.AsignadoPorUsuarioSistema).WithMany(p => p.UsuarioRolAsignadoPorUsuarioSistema)
                .HasForeignKey(d => d.AsignadoPorUsuarioSistemaId)
                .HasConstraintName("FK_UsuarioRol_AsignadoPorUsuarioSistema");

            entity.HasOne(d => d.RolSistema).WithMany(p => p.UsuarioRol)
                .HasForeignKey(d => d.RolSistemaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioRol_RolSistema");

            entity.HasOne(d => d.UsuarioSistema).WithMany(p => p.UsuarioRolUsuarioSistema)
                .HasForeignKey(d => d.UsuarioSistemaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioRol_UsuarioSistema");
        });

        modelBuilder.Entity<UsuarioSistema>(entity =>
        {
            entity.HasIndex(e => e.Correo, "UQ_UsuarioSistema_Correo").IsUnique();

            entity.HasIndex(e => e.NombreUsuario, "UQ_UsuarioSistema_NombreUsuario").IsUnique();

            entity.Property(e => e.UsuarioSistemaId).HasColumnName("UsuarioSistemaID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_UsuarioSistema_Activo");
            entity.Property(e => e.Correo).HasMaxLength(254);
            entity.Property(e => e.EmpleadoId).HasColumnName("EmpleadoID");
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_UsuarioSistema_FechaCreacion");
            entity.Property(e => e.HashContrasena).HasMaxLength(512);
            entity.Property(e => e.NombreUsuario).HasMaxLength(100);
            entity.Property(e => e.UltimoAcceso).HasPrecision(0);

            entity.HasOne(d => d.Empleado).WithMany(p => p.UsuarioSistema)
                .HasForeignKey(d => d.EmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UsuarioSistema_Empleado");
        });

        modelBuilder.Entity<Vehiculo>(entity =>
        {
            entity.HasIndex(e => e.Placa, "UQ_Vehiculo_Placa").IsUnique();

            entity.Property(e => e.VehiculoId).HasColumnName("VehiculoID");
            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Vehiculo_Activo");
            entity.Property(e => e.CapacidadCargaKg).HasColumnType("decimal(12, 3)");
            entity.Property(e => e.Marca).HasMaxLength(50);
            entity.Property(e => e.Modelo).HasMaxLength(50);
            entity.Property(e => e.Placa).HasMaxLength(12);
            entity.Property(e => e.SucursalId).HasColumnName("SucursalID");
            entity.Property(e => e.TipoVehiculoId).HasColumnName("TipoVehiculoID");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.Vehiculo)
                .HasForeignKey(d => d.SucursalId)
                .HasConstraintName("FK_Vehiculo_Sucursal");

            entity.HasOne(d => d.TipoVehiculo).WithMany(p => p.Vehiculo)
                .HasForeignKey(d => d.TipoVehiculoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Vehiculo_TipoVehiculo");
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasIndex(e => e.Folio, "UQ_Venta_Folio").IsUnique();

            entity.Property(e => e.VentaId).HasColumnName("VentaID");
            entity.Property(e => e.ClienteId).HasColumnName("ClienteID");
            entity.Property(e => e.DescuentoTotal).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.EstadoVenta)
                .HasMaxLength(20)
                .HasDefaultValue("COMPLETADA", "DF_Venta_Estado");
            entity.Property(e => e.FechaHoraVenta)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Venta_FechaHora");
            entity.Property(e => e.Folio).HasMaxLength(40);
            entity.Property(e => e.ImpuestoTotal).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.PedidoId).HasColumnName("PedidoID");
            entity.Property(e => e.Subtotal).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Total).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.TurnoCajaId).HasColumnName("TurnoCajaID");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Venta)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK_Venta_Cliente");

            entity.HasOne(d => d.PedidoNavigation).WithMany(p => p.VentaNavigation)
                .HasForeignKey(d => d.PedidoId)
                .HasConstraintName("FK_Venta_Pedido");

            entity.HasOne(d => d.TurnoCaja).WithMany(p => p.Venta)
                .HasForeignKey(d => d.TurnoCajaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Venta_TurnoCaja");
        });

        modelBuilder.Entity<ZonaEntrega>(entity =>
        {
            entity.HasIndex(e => new { e.SucursalId, e.Nombre }, "UQ_ZonaEntrega_Sucursal_Nombre").IsUnique();

            entity.Property(e => e.ZonaEntregaId).HasColumnName("ZonaEntregaID");
            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_ZonaEntrega_Activa");
            entity.Property(e => e.CodigoPostalId).HasColumnName("CodigoPostalID");
            entity.Property(e => e.FechaInicio).HasDefaultValueSql("(CONVERT([date],getdate()))", "DF_ZonaEntrega_FechaInicio");
            entity.Property(e => e.MunicipioId).HasColumnName("MunicipioID");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.RadioMaximoKm).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.SucursalId).HasColumnName("SucursalID");
            entity.Property(e => e.TarifaEntrega).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.Municipio).WithMany(p => p.ZonaEntrega)
                .HasForeignKey(d => d.MunicipioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ZonaEntrega_Municipio");

            entity.HasOne(d => d.Sucursal).WithMany(p => p.ZonaEntrega)
                .HasForeignKey(d => d.SucursalId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ZonaEntrega_Sucursal");

            entity.HasOne(d => d.CodigoPostal).WithMany(p => p.ZonaEntrega)
                .HasPrincipalKey(p => new { p.CodigoPostalId, p.MunicipioId })
                .HasForeignKey(d => new { d.CodigoPostalId, d.MunicipioId })
                .HasConstraintName("FK_ZonaEntrega_CodigoPostal_Municipio");
        });

        modelBuilder.Entity<ZonaOperativa>(entity =>
        {
            entity.HasIndex(e => new { e.RegionId, e.CodigoZona }, "UQ_ZonaOperativa_Region_Codigo").IsUnique();

            entity.Property(e => e.ZonaOperativaId).HasColumnName("ZonaOperativaID");
            entity.Property(e => e.Activa).HasDefaultValue(true, "DF_ZonaOperativa_Activa");
            entity.Property(e => e.CodigoZona).HasMaxLength(20);
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.RegionId).HasColumnName("RegionID");

            entity.HasOne(d => d.Region).WithMany(p => p.ZonaOperativa)
                .HasForeignKey(d => d.RegionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ZonaOperativa_Region");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
