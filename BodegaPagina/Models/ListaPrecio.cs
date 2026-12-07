using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ListaPrecio
{
    public int ListaPrecioId { get; set; }

    public string CodigoLista { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string Moneda { get; set; } = null!;

    public string TipoLista { get; set; } = null!;

    public DateOnly VigenciaInicio { get; set; }

    public DateOnly? VigenciaFin { get; set; }

    public bool Activa { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<PrecioProducto> PrecioProducto { get; set; } = new List<PrecioProducto>();
}
