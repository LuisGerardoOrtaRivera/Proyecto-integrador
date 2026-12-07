using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class ContactoProveedor
{
    public int ContactoProveedorId { get; set; }

    public int ProveedorId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Apellido { get; set; }

    public string? Puesto { get; set; }

    public string? Correo { get; set; }

    public string? Telefono { get; set; }

    public bool EsContactoPrincipal { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaAlta { get; set; }

    public virtual Proveedor Proveedor { get; set; } = null!;
}
