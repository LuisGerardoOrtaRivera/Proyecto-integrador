using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Empresa
{
    public int EmpresaId { get; set; }

    public string RazonSocial { get; set; } = null!;

    public string? NombreComercial { get; set; }

    public string? Rfc { get; set; }

    public string? CorreoContacto { get; set; }

    public string? TelefonoContacto { get; set; }

    public bool Activa { get; set; }

    public DateTime FechaAlta { get; set; }

    public virtual ICollection<Departamento> Departamento { get; set; } = new List<Departamento>();

    public virtual ICollection<Empleado> Empleado { get; set; } = new List<Empleado>();

    public virtual ICollection<Region> Region { get; set; } = new List<Region>();

    public virtual ICollection<Sucursal> Sucursal { get; set; } = new List<Sucursal>();
}
