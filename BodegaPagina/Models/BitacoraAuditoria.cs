using System;
using System.Collections.Generic;

namespace BodegaPagina.Models;

public partial class BitacoraAuditoria
{
    public int BitacoraAuditoriaId { get; set; }

    public int? UsuarioSistemaId { get; set; }

    public DateTime FechaEvento { get; set; }

    public string TipoEvento { get; set; } = null!;

    public string? TablaAfectada { get; set; }

    public int? RegistroId { get; set; }

    public string Resultado { get; set; } = null!;

    public string? DireccionIp { get; set; }

    public string? AgenteUsuario { get; set; }

    public string? DatosAntes { get; set; }

    public string? DatosDespues { get; set; }

    public virtual UsuarioSistema? UsuarioSistema { get; set; }
}
