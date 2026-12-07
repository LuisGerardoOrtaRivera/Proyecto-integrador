using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Colonia
{
    public int ColoniaId { get; set; }

    public int MunicipioId { get; set; }

    public int CodigoPostalId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? TipoAsentamiento { get; set; }

    public bool Activa { get; set; }

    public virtual CodigoPostal CodigoPostal { get; set; } = null!;

    public virtual ICollection<Direccion> Direccion { get; set; } = new List<Direccion>();

    public virtual Municipio Municipio { get; set; } = null!;
}
