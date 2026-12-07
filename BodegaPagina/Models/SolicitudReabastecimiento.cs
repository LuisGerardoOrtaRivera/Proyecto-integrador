using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class SolicitudReabastecimiento
{
    public int SolicitudReabastecimientoId { get; set; }

    public string Folio { get; set; } = null!;

    public int AlmacenId { get; set; }

    public int SolicitadoPorEmpleadoId { get; set; }

    public int? UsuarioSistemaId { get; set; }

    public DateTime FechaSolicitud { get; set; }

    public DateOnly? FechaRequerida { get; set; }

    public string Prioridad { get; set; } = null!;

    public string Estado { get; set; } = null!;

    public string? Observaciones { get; set; }

    public virtual Almacen Almacen { get; set; } = null!;

    public virtual ICollection<DetalleSolicitudReabastecimiento> DetalleSolicitudReabastecimiento { get; set; } = new List<DetalleSolicitudReabastecimiento>();

    public virtual Empleado SolicitadoPorEmpleado { get; set; } = null!;

    public virtual UsuarioSistema? UsuarioSistema { get; set; }
}
