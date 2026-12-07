using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ClienteProgramaLealtad
{
    public int ClienteProgramaLealtadId { get; set; }

    public int ClienteId { get; set; }

    public int ProgramaLealtadId { get; set; }

    public int? NivelLealtadId { get; set; }

    public DateTime FechaInscripcion { get; set; }

    public DateTime? FechaBaja { get; set; }

    public string Estado { get; set; } = null!;

    public virtual Cliente Cliente { get; set; } = null!;

    public virtual ICollection<MovimientoPuntos> MovimientoPuntos { get; set; } = new List<MovimientoPuntos>();

    public virtual NivelLealtad? NivelLealtad { get; set; }

    public virtual ProgramaLealtad ProgramaLealtad { get; set; } = null!;
}
