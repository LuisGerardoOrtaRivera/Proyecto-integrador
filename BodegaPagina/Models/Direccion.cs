using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Direccion
{
    public int DireccionId { get; set; }

    public int? CodigoPostalId { get; set; }

    public int? ColoniaId { get; set; }

    public string Calle { get; set; } = null!;

    public string? NumeroExterior { get; set; }

    public string? NumeroInterior { get; set; }

    public string? Referencias { get; set; }

    public decimal? Latitud { get; set; }

    public decimal? Longitud { get; set; }

    public bool EsValidada { get; set; }

    public DateTime? FechaValidacion { get; set; }

    public virtual ICollection<ClienteDireccion> ClienteDireccion { get; set; } = new List<ClienteDireccion>();

    public virtual CodigoPostal? CodigoPostal { get; set; }

    public virtual Colonia? Colonia { get; set; }

    public virtual ICollection<EmpleadoDireccion> EmpleadoDireccion { get; set; } = new List<EmpleadoDireccion>();

    public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();

    public virtual ICollection<Sucursal> Sucursal { get; set; } = new List<Sucursal>();
}
