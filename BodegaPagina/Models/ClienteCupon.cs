using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ClienteCupon
{
    public int ClienteCuponId { get; set; }

    public int ClienteId { get; set; }

    public int CuponId { get; set; }

    public int? VentaId { get; set; }

    public DateTime FechaAsignacion { get; set; }

    public DateTime? FechaCanje { get; set; }

    public string Estado { get; set; } = null!;

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual Cupon Cupon { get; set; } = null!;

    public virtual Venta? Venta { get; set; }
}
