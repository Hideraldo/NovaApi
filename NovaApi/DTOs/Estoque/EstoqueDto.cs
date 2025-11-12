using NovaApi.DTOs.Comentario;

namespace NovaApi.DTOs.Estoque;

public class EstoqueDto
{
    public int Id { get; set; }
    public string Symbol { get; set; } = string.Empty;
    public string NomeEmpresa { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public decimal UltDividendo { get; set; }
    public string Industria { get; set; } = string.Empty;
    public long MarketCap { get; set; }
    public List<ComentarioDto> Comentarios { get; set; } = new();
}
