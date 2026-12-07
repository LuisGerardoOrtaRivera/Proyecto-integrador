using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class EstadoDevolucion
{
    public int EstadoDevolucionId { get; set; }

    public string CodigoEstado { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public bool EsFinal { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Devolucion> Devolucion { get; set; } = new List<Devolucion>();
}
