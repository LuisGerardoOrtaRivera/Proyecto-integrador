using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ClienteDireccion
{
    public int ClienteDireccionId { get; set; }

    public int ClienteId { get; set; }

    public int DireccionId { get; set; }

    public int TipoDireccionId { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public bool EsPrincipal { get; set; }

    public string? InstruccionesEntrega { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual Direccion Direccion { get; set; } = null!;

    public virtual TipoDireccion TipoDireccion { get; set; } = null!;
}
