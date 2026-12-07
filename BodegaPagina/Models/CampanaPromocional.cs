using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class CampanaPromocional
{
    public int CampanaPromocionalId { get; set; }

    public string CodigoCampana { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public string Estado { get; set; } = null!;

    public decimal? Presupuesto { get; set; }

    public int? UsuarioSistemaId { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<CampanaProducto> CampanaProducto { get; set; } = new List<CampanaProducto>();

    public virtual ICollection<Cupon> Cupon { get; set; } = new List<Cupon>();

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual ICollection<Promocion> Promocion { get; set; } = new List<Promocion>();

    public virtual UsuarioSistema? UsuarioSistema { get; set; }
}
