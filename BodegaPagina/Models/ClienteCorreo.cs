using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ClienteCorreo
{
    public int ClienteCorreoId { get; set; }

    public int ClienteId { get; set; }

    public string Correo { get; set; } = null!;

    public bool EsPrincipal { get; set; }

    public bool EsVerificado { get; set; }

    public DateTime? FechaVerificacion { get; set; }

    public DateTime FechaAlta { get; set; }

    public virtual Cliente Cliente { get; set; } = null!;
}
