using System.ComponentModel.DataAnnotations.Schema;

namespace BodegaPagina.Models;

// Extensiones partial sobre entidades generadas (no editar los archivos originales de Models/).

public partial class Empleado
{
    [NotMapped]
    public string NombreCompleto =>
        string.Join(" ", new[] { Nombres, ApellidoPaterno, ApellidoMaterno }
            .Where(s => !string.IsNullOrWhiteSpace(s)));
}

public partial class Cliente
{
    [NotMapped]
    public string NombreCompleto =>
        string.Join(" ", new[] { Nombres, ApellidoPaterno, ApellidoMaterno }
            .Where(s => !string.IsNullOrWhiteSpace(s)));
}
