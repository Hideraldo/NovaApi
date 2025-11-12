using System.ComponentModel.DataAnnotations;

namespace NovaApi.DTOs.Account;

public class RegistroDto
{
    [Required]
    public string? Username { get; set; }
    [Required]
    [EmailAddress]
    public string? Email { get; set; }
    [Required]
    [MinLength(5, ErrorMessage = "A senha deve ter no mínimo 5 caracteres.")]
    public string? Password { get; set; }
}
