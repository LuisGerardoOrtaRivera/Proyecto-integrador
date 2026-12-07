using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Estado
{
    public int EstadoId { get; set; }

    public int PaisId { get; set; }

    public string ClaveEstado { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<Municipio> Municipio { get; set; } = new List<Municipio>();

    public virtual Pais Pais { get; set; } = null!;
}
