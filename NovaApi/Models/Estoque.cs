using System.ComponentModel.DataAnnotations.Schema;

namespace NovaApi.Models;

[Table("Estoques")]
public class Estoque
{
    public int Id { get; set; }
    [Column(TypeName = "varchar(15)")]
    public string Symbol { get; set; } = string.Empty;
    [Column(TypeName = "varchar(100)")]
    public string NomeEmpresa { get; set; } = string.Empty;
    [Column(TypeName = "decimal(18,2)")]
    public decimal Valor { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal UltDividendo { get; set; }
    [Column(TypeName = "varchar(100)")]
    public string Industria { get; set; } = string.Empty;
    [Column(TypeName = "decimal(18,2)")]
    public long MarketCap { get; set; }
    public List<Comentario> Comentarios { get; set; } = new List<Comentario>();
    public List<Portfolio> Portfolios { get; set; } = new List<Portfolio>();
}
