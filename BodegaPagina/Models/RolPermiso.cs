using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class RolPermiso
{
    public int RolSistemaId { get; set; }

    public int PermisoSistemaId { get; set; }

    public DateTime FechaAsignacion { get; set; }

    public int? AsignadoPorUsuarioSistemaId { get; set; }

    public virtual UsuarioSistema? AsignadoPorUsuarioSistema { get; set; }

    public virtual PermisoSistema PermisoSistema { get; set; } = null!;

    public virtual RolSistema RolSistema { get; set; } = null!;
}
