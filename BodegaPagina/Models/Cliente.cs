using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Cliente
{
    public int ClienteId { get; set; }

    public int TipoClienteId { get; set; }

    public string CodigoCliente { get; set; } = null!;

    public string Nombres { get; set; } = null!;

    public string? ApellidoPaterno { get; set; }

    public string? ApellidoMaterno { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public string? Rfc { get; set; }

    public string? Sexo { get; set; }

    public DateTime FechaRegistro { get; set; }

    public bool EsActivo { get; set; }

    public bool AceptaAvisosPrivacidad { get; set; }

    public virtual ICollection<ClienteCorreo> ClienteCorreo { get; set; } = new List<ClienteCorreo>();

    public virtual ICollection<ClienteCupon> ClienteCupon { get; set; } = new List<ClienteCupon>();

    public virtual ICollection<ClienteDireccion> ClienteDireccion { get; set; } = new List<ClienteDireccion>();

    public virtual ICollection<ClienteProgramaLealtad> ClienteProgramaLealtad { get; set; } = new List<ClienteProgramaLealtad>();

    public virtual ICollection<ClienteTelefono> ClienteTelefono { get; set; } = new List<ClienteTelefono>();

    public virtual ICollection<Devolucion> Devolucion { get; set; } = new List<Devolucion>();

    public virtual ICollection<Factura> Factura { get; set; } = new List<Factura>();

    public virtual ICollection<Pedido> Pedido { get; set; } = new List<Pedido>();

    public virtual TipoCliente TipoCliente { get; set; } = null!;

    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
