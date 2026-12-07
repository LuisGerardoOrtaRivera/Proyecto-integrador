using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Factura
{
    public int FacturaId { get; set; }

    public int VentaId { get; set; }

    public int? ClienteId { get; set; }

    public string? FolioFiscal { get; set; }

    public Guid? Uuidfiscal { get; set; }

    public string? Serie { get; set; }

    public string? Folio { get; set; }

    public DateTime FechaEmision { get; set; }

    public string EstadoFactura { get; set; } = null!;

    public decimal Subtotal { get; set; }

    public decimal ImpuestoTotal { get; set; }

    public decimal Total { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual Venta Venta { get; set; } = null!;
}
