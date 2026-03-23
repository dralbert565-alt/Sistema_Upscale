using System.ComponentModel.DataAnnotations;
using Prueba_Upscale.Models.Enums;

namespace Prueba_Upscale.Models.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "El usuario es requerido.")]
    public string DocumentType { get; set; } = "DNI";

    [Required(ErrorMessage = "El usuario es requerido.")]
    public string DocumentNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es requerida.")]
    public string Password { get; set; } = string.Empty;
}
