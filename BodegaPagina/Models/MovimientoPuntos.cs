using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class MovimientoPuntos
{
    public int MovimientoPuntosId { get; set; }

    public int ClienteProgramaLealtadId { get; set; }

    public int? VentaId { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public decimal Puntos { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public DateOnly? FechaVencimiento { get; set; }

    public string? Referencia { get; set; }

    public string? Descripcion { get; set; }

    public virtual ClienteProgramaLealtad ClienteProgramaLealtad { get; set; } = null!;

    public virtual Venta? Venta { get; set; }
}
