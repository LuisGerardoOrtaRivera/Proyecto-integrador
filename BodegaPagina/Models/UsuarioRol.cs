using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class UsuarioRol
{
    public int UsuarioSistemaId { get; set; }

    public int RolSistemaId { get; set; }

    public DateTime FechaAsignacion { get; set; }

    public int? AsignadoPorUsuarioSistemaId { get; set; }

    public DateTime? FechaFin { get; set; }

    public bool Activo { get; set; }

    public virtual UsuarioSistema? AsignadoPorUsuarioSistema { get; set; }

    public virtual RolSistema RolSistema { get; set; } = null!;

    public virtual UsuarioSistema UsuarioSistema { get; set; } = null!;
}
