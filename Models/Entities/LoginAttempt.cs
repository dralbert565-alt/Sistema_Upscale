namespace Prueba_Upscale.Models.Entities;

public class LoginAttempt
{
    public int Id { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public bool Success { get; set; }
    public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;
    public string? IpAddress { get; set; }
}