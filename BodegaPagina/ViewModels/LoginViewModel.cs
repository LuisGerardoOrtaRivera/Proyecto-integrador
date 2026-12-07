using System.ComponentModel.DataAnnotations;

namespace BodegaPagina.ViewModels;

/// <summary>
/// Modelo de vista para el formulario de inicio de sesión de Bodegamax.
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "Ingresa tu usuario o correo.")]
    [Display(Name = "Usuario o correo")]
    public string UsuarioOCorreo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresa tu contraseña.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Contrasena { get; set; } = string.Empty;

    [Display(Name = "Mantener sesión iniciada")]
    public bool Recordarme { get; set; }

    public string? ReturnUrl { get; set; }
}
