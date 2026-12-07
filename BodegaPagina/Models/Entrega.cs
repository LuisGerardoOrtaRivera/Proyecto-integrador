using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Entrega
{
    public int EntregaId { get; set; }

    public int PedidoId { get; set; }

    public string CodigoSeguimiento { get; set; } = null!;

    public string EstadoEntrega { get; set; } = null!;

    public DateTime FechaAsignacion { get; set; }

    public DateTime? FechaSalida { get; set; }

    public DateTime? FechaEntregaEstimada { get; set; }

    public DateTime? FechaEntregada { get; set; }

    public byte IntentosEntrega { get; set; }

    public string? RecibidoPor { get; set; }

    public string? Observaciones { get; set; }

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual ICollection<ParadaRuta> ParadaRuta { get; set; } = new List<ParadaRuta>();

    public virtual Pedido Pedido { get; set; } = null!;

    public virtual ICollection<SeguimientoEntrega> SeguimientoEntrega { get; set; } = new List<SeguimientoEntrega>();
}
