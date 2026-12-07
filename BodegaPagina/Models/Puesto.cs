using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Puesto
{
    public int PuestoId { get; set; }

    public int DepartamentoId { get; set; }

    public string CodigoPuesto { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public byte? NivelPuesto { get; set; }

    public decimal? SalarioMinimo { get; set; }

    public decimal? SalarioMaximo { get; set; }

    public bool Activo { get; set; }

    public virtual Departamento Departamento { get; set; } = null!;

    public virtual ICollection<EmpleadoDepartamento> EmpleadoDepartamento { get; set; } = new List<EmpleadoDepartamento>();
}
