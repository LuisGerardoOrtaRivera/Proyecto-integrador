using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class CodigoPostal
{
    public int CodigoPostalId { get; set; }

    public int MunicipioId { get; set; }

    public string Codigo { get; set; } = null!;

    public string? Localidad { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Colonia> Colonia { get; set; } = new List<Colonia>();

    public virtual ICollection<Direccion> Direccion { get; set; } = new List<Direccion>();

    public virtual Municipio Municipio { get; set; } = null!;

    public virtual ICollection<ZonaEntrega> ZonaEntrega { get; set; } = new List<ZonaEntrega>();
}
