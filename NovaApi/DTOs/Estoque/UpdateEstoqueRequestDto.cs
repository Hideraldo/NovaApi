using System.ComponentModel.DataAnnotations;

namespace NovaApi.DTOs.Estoque;

public class UpdateEstoqueRequestDto
{
    [Required]
    [MinLength(1, ErrorMessage = "Símbolo tem que ter mais de um caractere.")]
    [MaxLength(15, ErrorMessage = "Símbolo não pode ter mais de quinze caracteres.")]
    public string Symbol { get; set; } = string.Empty;
    [Required]
    [MinLength(3, ErrorMessage = "Nome da empresa tem que ter mais de três caracteres.")]
    [MaxLength(100, ErrorMessage = "Nome da empresa não pode ter mais de cem caracteres.")]
    public string NomeEmpresa { get; set; } = string.Empty;
    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Valor deve ser maior que zero.")]
    public decimal Valor { get; set; }
    [Required]
    [Range(0.0, double.MaxValue, ErrorMessage = "Último dividendo não pode ser negativo.")]
    public decimal UltDividendo { get; set; }
    [Required]
    [MinLength(3, ErrorMessage = "Indústria tem que ter mais de três caracteres.")]
    [MaxLength(50, ErrorMessage = "Indústria não pode ter mais de cinquenta caracteres.")]
    public string Industria { get; set; } = string.Empty;
    [Range(0, long.MaxValue)]
    public long MarketCap { get; set; }
}
