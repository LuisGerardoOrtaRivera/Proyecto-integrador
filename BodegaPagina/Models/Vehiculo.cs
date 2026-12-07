using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Vehiculo
{
    public int VehiculoId { get; set; }

    public int TipoVehiculoId { get; set; }

    public int? SucursalId { get; set; }

    public string Placa { get; set; } = null!;

    public string? Marca { get; set; }

    public string? Modelo { get; set; }

    public short? Anio { get; set; }

    public decimal CapacidadCargaKg { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<RutaEntrega> RutaEntrega { get; set; } = new List<RutaEntrega>();

    public virtual Sucursal? Sucursal { get; set; }

    public virtual TipoVehiculo TipoVehiculo { get; set; } = null!;
}
