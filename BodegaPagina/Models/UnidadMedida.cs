using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class UnidadMedida
{
    public int UnidadMedidaId { get; set; }

    public string CodigoUnidad { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Abreviatura { get; set; } = null!;

    public string TipoMagnitud { get; set; } = null!;

    public bool EsUnidadBase { get; set; }

    public decimal FactorConversionBase { get; set; }

    public bool Activa { get; set; }

    public virtual ICollection<DetallePedido> DetallePedido { get; set; } = new List<DetallePedido>();

    public virtual ICollection<PresentacionProducto> PresentacionProducto { get; set; } = new List<PresentacionProducto>();

    public virtual ICollection<Producto> Producto { get; set; } = new List<Producto>();
}
