using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Almacen
{
    public int AlmacenId { get; set; }

    public int SucursalId { get; set; }

    public int TipoAlmacenId { get; set; }

    public string CodigoAlmacen { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Ubicacion { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaAlta { get; set; }

    public virtual ICollection<AjusteInventarioDevolucion> AjusteInventarioDevolucion { get; set; } = new List<AjusteInventarioDevolucion>();

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual ICollection<Inventario> Inventario { get; set; } = new List<Inventario>();

    public virtual ICollection<MovimientoInventario> MovimientoInventario { get; set; } = new List<MovimientoInventario>();

    public virtual ICollection<RecepcionCompra> RecepcionCompra { get; set; } = new List<RecepcionCompra>();

    public virtual ICollection<SolicitudReabastecimiento> SolicitudReabastecimiento { get; set; } = new List<SolicitudReabastecimiento>();

    public virtual Sucursal Sucursal { get; set; } = null!;

    public virtual TipoAlmacen TipoAlmacen { get; set; } = null!;
}
