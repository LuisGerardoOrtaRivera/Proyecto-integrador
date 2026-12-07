using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Producto
{
    public int ProductoId { get; set; }

    public string Sku { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? MarcaId { get; set; }

    public int UnidadMedidaId { get; set; }

    public int? SubcategoriaProductoId { get; set; }

    public int? UsuarioAltaId { get; set; }

    public bool EsPesable { get; set; }

    public bool PermiteVentaFraccionada { get; set; }

    public bool ControlaInventario { get; set; }

    public short? DiasVidaUtil { get; set; }

    public string Estado { get; set; } = null!;

    public DateTime FechaAlta { get; set; }

    public virtual ICollection<AjusteInventarioDevolucion> AjusteInventarioDevolucion { get; set; } = new List<AjusteInventarioDevolucion>();

    public virtual ICollection<CampanaProducto> CampanaProducto { get; set; } = new List<CampanaProducto>();

    public virtual ICollection<CodigoBarrasProducto> CodigoBarrasProducto { get; set; } = new List<CodigoBarrasProducto>();

    public virtual ICollection<DetalleDevolucion> DetalleDevolucion { get; set; } = new List<DetalleDevolucion>();

    public virtual ICollection<DetalleOrdenCompra> DetalleOrdenCompra { get; set; } = new List<DetalleOrdenCompra>();

    public virtual ICollection<DetallePedido> DetallePedido { get; set; } = new List<DetallePedido>();

    public virtual ICollection<DetalleSolicitudReabastecimiento> DetalleSolicitudReabastecimiento { get; set; } = new List<DetalleSolicitudReabastecimiento>();

    public virtual ICollection<DetalleVenta> DetalleVenta { get; set; } = new List<DetalleVenta>();

    public virtual ICollection<Inventario> Inventario { get; set; } = new List<Inventario>();

    public virtual Marca? Marca { get; set; }

    public virtual ICollection<MovimientoInventario> MovimientoInventario { get; set; } = new List<MovimientoInventario>();

    public virtual ICollection<PrecioProducto> PrecioProducto { get; set; } = new List<PrecioProducto>();

    public virtual ICollection<PresentacionProducto> PresentacionProducto { get; set; } = new List<PresentacionProducto>();

    public virtual ICollection<ProductoCategoria> ProductoCategoria { get; set; } = new List<ProductoCategoria>();

    public virtual ICollection<ProductoImpuesto> ProductoImpuesto { get; set; } = new List<ProductoImpuesto>();

    public virtual ICollection<ProductoPromocion> ProductoPromocion { get; set; } = new List<ProductoPromocion>();

    public virtual ICollection<ProductoProveedor> ProductoProveedor { get; set; } = new List<ProductoProveedor>();

    public virtual SubcategoriaProducto? SubcategoriaProducto { get; set; }

    public virtual UnidadMedida UnidadMedida { get; set; } = null!;

    public virtual UsuarioSistema? UsuarioAlta { get; set; }
}
