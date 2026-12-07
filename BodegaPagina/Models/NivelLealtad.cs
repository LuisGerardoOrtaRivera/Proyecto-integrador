using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class NivelLealtad
{
    public int NivelLealtadId { get; set; }

    public int ProgramaLealtadId { get; set; }

    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public decimal UmbralPuntos { get; set; }

    public decimal MultiplicadorPuntos { get; set; }

    public decimal DescuentoPorcentaje { get; set; }

    public bool EsActivo { get; set; }

    public virtual ICollection<ClienteProgramaLealtad> ClienteProgramaLealtad { get; set; } = new List<ClienteProgramaLealtad>();

    public virtual ProgramaLealtad ProgramaLealtad { get; set; } = null!;
}
