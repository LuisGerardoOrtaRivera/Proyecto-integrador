using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Marca
{
    public int MarcaId { get; set; }

    public string CodigoMarca { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? PaisOrigen { get; set; }

    public string? SitioWeb { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Producto> Producto { get; set; } = new List<Producto>();
}
