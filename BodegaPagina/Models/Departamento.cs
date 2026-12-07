using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Departamento
{
    public int DepartamentoId { get; set; }

    public int EmpresaId { get; set; }

    public int? SucursalId { get; set; }

    public int? DepartamentoSuperiorId { get; set; }

    public string CodigoDepartamento { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activo { get; set; }

    public virtual Departamento? DepartamentoSuperior { get; set; }

    public virtual ICollection<EmpleadoDepartamento> EmpleadoDepartamento { get; set; } = new List<EmpleadoDepartamento>();

    public virtual Empresa Empresa { get; set; } = null!;

    public virtual ICollection<Departamento> InverseDepartamentoSuperior { get; set; } = new List<Departamento>();

    public virtual ICollection<Puesto> Puesto { get; set; } = new List<Puesto>();

    public virtual Sucursal? Sucursal { get; set; }
}
