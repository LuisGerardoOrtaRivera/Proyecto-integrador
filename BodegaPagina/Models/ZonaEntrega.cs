using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ZonaEntrega
{
    public int ZonaEntregaId { get; set; }

    public int SucursalId { get; set; }

    public int MunicipioId { get; set; }

    public int? CodigoPostalId { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal TarifaEntrega { get; set; }

    public decimal? RadioMaximoKm { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public bool Activa { get; set; }

    public virtual CodigoPostal? CodigoPostal { get; set; }

    public virtual Municipio Municipio { get; set; } = null!;

    public virtual Sucursal Sucursal { get; set; } = null!;
}
