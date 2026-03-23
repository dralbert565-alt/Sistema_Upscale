using Prueba_Upscale.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace Prueba_Upscale.Models.DTOs;

public class LoginDto
{
    public string DocumentType { get; set; } = "DNI";
    public string DocumentNumber { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
