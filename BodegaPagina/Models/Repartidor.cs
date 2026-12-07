using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Repartidor
{
    public int RepartidorId { get; set; }

    public int EmpleadoId { get; set; }

    public string CodigoRepartidor { get; set; } = null!;

    public string? NumeroLicencia { get; set; }

    public DateOnly? FechaVencimientoLicencia { get; set; }

    public string? TelefonoContacto { get; set; }

    public bool Activo { get; set; }

    public virtual Empleado Empleado { get; set; } = null!;

    public virtual ICollection<RutaEntrega> RutaEntrega { get; set; } = new List<RutaEntrega>();

    public virtual ICollection<SeguimientoEntrega> SeguimientoEntrega { get; set; } = new List<SeguimientoEntrega>();
}
