using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ParadaRuta
{
    public int ParadaRutaId { get; set; }

    public int RutaEntregaId { get; set; }

    public int EntregaId { get; set; }

    public short NumeroParada { get; set; }

    public DateTime? FechaHoraEstimadaLlegada { get; set; }

    public DateTime? FechaHoraLlegadaReal { get; set; }

    public string ResultadoParada { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual Entrega Entrega { get; set; } = null!;

    public virtual RutaEntrega RutaEntrega { get; set; } = null!;
}
