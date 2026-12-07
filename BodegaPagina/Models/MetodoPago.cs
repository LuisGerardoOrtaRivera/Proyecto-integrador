using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class MetodoPago
{
    public int MetodoPagoId { get; set; }

    public string CodigoMetodo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public bool RequiereTerminal { get; set; }

    public bool PermiteCambio { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<PagoVenta> PagoVenta { get; set; } = new List<PagoVenta>();
}
