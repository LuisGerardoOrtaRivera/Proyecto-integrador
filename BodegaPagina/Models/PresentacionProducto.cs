using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class PresentacionProducto
{
    public int PresentacionProductoId { get; set; }

    public int ProductoId { get; set; }

    public int UnidadMedidaId { get; set; }

    public string CodigoPresentacion { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public decimal FactorConversion { get; set; }

    public bool PermiteVenta { get; set; }

    public bool Activa { get; set; }

    public virtual Producto Producto { get; set; } = null!;

    public virtual UnidadMedida UnidadMedida { get; set; } = null!;
}
