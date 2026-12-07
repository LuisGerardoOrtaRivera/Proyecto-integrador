using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class RutaEntrega
{
    public int RutaEntregaId { get; set; }

    public string NumeroRuta { get; set; } = null!;

    public int SucursalId { get; set; }

    public int RepartidorId { get; set; }

    public int VehiculoId { get; set; }

    public DateOnly FechaRuta { get; set; }

    public TimeOnly? HoraInicioProgramada { get; set; }

    public TimeOnly? HoraFinProgramada { get; set; }

    public string EstadoRuta { get; set; } = null!;

    public decimal? KilometrosEstimados { get; set; }

    public string? Observaciones { get; set; }

    public virtual ICollection<ParadaRuta> ParadaRuta { get; set; } = new List<ParadaRuta>();

    public virtual Repartidor Repartidor { get; set; } = null!;

    public virtual Sucursal Sucursal { get; set; } = null!;

    public virtual Vehiculo Vehiculo { get; set; } = null!;
}
