using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class RolSistema
{
    public int RolSistemaId { get; set; }

    public string CodigoRol { get; set; } = null!;

    public string NombreRol { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool EsRolSistema { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual ICollection<RolPermiso> RolPermiso { get; set; } = new List<RolPermiso>();

    public virtual ICollection<UsuarioRol> UsuarioRol { get; set; } = new List<UsuarioRol>();
}
