using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class TipoDireccion
{
    public int TipoDireccionId { get; set; }

    public string CodigoTipoDireccion { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public bool AplicaAcliente { get; set; }

    public bool AplicaAempleado { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<ClienteDireccion> ClienteDireccion { get; set; } = new List<ClienteDireccion>();

    public virtual ICollection<EmpleadoDireccion> EmpleadoDireccion { get; set; } = new List<EmpleadoDireccion>();
}
