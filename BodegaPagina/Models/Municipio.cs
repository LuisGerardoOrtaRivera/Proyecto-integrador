using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Municipio
{
    public int MunicipioId { get; set; }

    public int EstadoId { get; set; }

    public string? ClaveMunicipio { get; set; }

    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; }

    public virtual ICollection<CodigoPostal> CodigoPostal { get; set; } = new List<CodigoPostal>();

    public virtual ICollection<Colonia> Colonia { get; set; } = new List<Colonia>();

    public virtual Estado Estado { get; set; } = null!;

    public virtual ICollection<ZonaEntrega> ZonaEntrega { get; set; } = new List<ZonaEntrega>();
}
