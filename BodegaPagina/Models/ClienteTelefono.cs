using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ClienteTelefono
{
    public int ClienteTelefonoId { get; set; }

    public int ClienteId { get; set; }

    public string Telefono { get; set; } = null!;

    public string TipoTelefono { get; set; } = null!;

    public bool EsPrincipal { get; set; }

    public bool EsVerificado { get; set; }

    public DateTime? FechaVerificacion { get; set; }

    public DateTime FechaAlta { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;
}
