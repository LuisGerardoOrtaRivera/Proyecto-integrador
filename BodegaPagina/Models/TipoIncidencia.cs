using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class TipoIncidencia
{
    public int TipoIncidenciaId { get; set; }

    public string CodigoTipoIncidencia { get; set; } = null!;

    public string NombreTipoIncidencia { get; set; } = null!;

    public string? Descripcion { get; set; }

    public byte PrioridadPredeterminada { get; set; }

    public int? TiempoObjetivoResolucionHoras { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();
}
