using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class TipoVehiculo
{
    public int TipoVehiculoId { get; set; }

    public string CodigoTipoVehiculo { get; set; } = null!;

    public string NombreTipoVehiculo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal? CapacidadCargaKg { get; set; }

    public decimal? CapacidadVolumenM3 { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Vehiculo> Vehiculo { get; set; } = new List<Vehiculo>();
}
