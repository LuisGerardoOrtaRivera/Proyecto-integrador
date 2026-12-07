using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Cupon
{
    public int CuponId { get; set; }

    public int? CampanaPromocionalId { get; set; }

    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string TipoBeneficio { get; set; } = null!;

    public decimal ValorBeneficio { get; set; }

    public decimal CompraMinima { get; set; }

    public int? LimiteUsosTotal { get; set; }

    public int LimiteUsosPorCliente { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public bool EsActivo { get; set; }

    public virtual CampanaPromocional? CampanaPromocional { get; set; }

    public virtual ICollection<ClienteCupon> ClienteCupon { get; set; } = new List<ClienteCupon>();
}
