using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ProgramaLealtad
{
    public int ProgramaLealtadId { get; set; }

    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal PuntosPorPeso { get; set; }

    public decimal ValorPesoPorPunto { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly? FechaFin { get; set; }

    public bool EsActivo { get; set; }

    public virtual ICollection<ClienteProgramaLealtad> ClienteProgramaLealtad { get; set; } = new List<ClienteProgramaLealtad>();

    public virtual ICollection<NivelLealtad> NivelLealtad { get; set; } = new List<NivelLealtad>();
}
