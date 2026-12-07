using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Proveedor
{
    public int ProveedorId { get; set; }

    public string RazonSocial { get; set; } = null!;

    public string? NombreComercial { get; set; }

    public string Rfc { get; set; } = null!;

    public string? RegimenFiscal { get; set; }

    public string? CorreoFacturacion { get; set; }

    public string? Telefono { get; set; }

    public string PaisOrigen { get; set; } = null!;

    public int PlazoCreditoDias { get; set; }

    public bool Activo { get; set; }

    public DateTime FechaAlta { get; set; }

    public DateTime FechaActualizacion { get; set; }

    public virtual ICollection<ContactoProveedor> ContactoProveedor { get; set; } = new List<ContactoProveedor>();

    public virtual ICollection<OrdenCompra> OrdenCompra { get; set; } = new List<OrdenCompra>();

    public virtual ICollection<ProductoProveedor> ProductoProveedor { get; set; } = new List<ProductoProveedor>();
}
