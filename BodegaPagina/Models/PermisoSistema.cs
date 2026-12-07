using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class PermisoSistema
{
    public int PermisoSistemaId { get; set; }

    public string CodigoPermiso { get; set; } = null!;

    public string NombrePermiso { get; set; } = null!;

    public string Modulo { get; set; } = null!;

    public string Recurso { get; set; } = null!;

    public string Accion { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<RolPermiso> RolPermiso { get; set; } = new List<RolPermiso>();
}
