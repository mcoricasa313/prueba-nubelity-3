using System.ComponentModel.DataAnnotations;

namespace pruebatecnica.nubelity.Models.Dtos;

public sealed class LoginRequest
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [MinLength(2, ErrorMessage = "El usuario debe tener al menos 2 caracteres.")]
    [MaxLength(64, ErrorMessage = "El usuario no puede superar 64 caracteres.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(4, ErrorMessage = "La contraseña debe tener al menos 4 caracteres.")]
    [MaxLength(128, ErrorMessage = "La contraseña no puede superar 128 caracteres.")]
    public string Password { get; set; } = string.Empty;
}

public sealed record LoginResponse(string AccessToken, DateTime ExpiresAtUtc);
