using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class MotivoDevolucion
{
    public int MotivoDevolucionId { get; set; }

    public string CodigoMotivo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool RequiereComentario { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<Devolucion> Devolucion { get; set; } = new List<Devolucion>();
}
