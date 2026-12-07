using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class Reembolso
{
    public int ReembolsoId { get; set; }

    public string NumeroReembolso { get; set; } = null!;

    public int DevolucionId { get; set; }

    public int MetodoReembolsoId { get; set; }

    public int? PagoVentaId { get; set; }

    public decimal Importe { get; set; }

    public string EstadoReembolso { get; set; } = null!;

    public DateTime FechaSolicitud { get; set; }

    public DateTime? FechaProcesamiento { get; set; }

    public string? ReferenciaTransaccion { get; set; }

    public virtual Devolucion Devolucion { get; set; } = null!;

    public virtual ICollection<Incidencia> Incidencia { get; set; } = new List<Incidencia>();

    public virtual MetodoReembolso MetodoReembolso { get; set; } = null!;

    public virtual PagoVenta? PagoVenta { get; set; }
}
