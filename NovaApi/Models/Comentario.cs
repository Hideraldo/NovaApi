using System.ComponentModel.DataAnnotations.Schema;

namespace NovaApi.Models;

[Table("Comentarios")]
public class Comentario
{
    public int Id { get; set; }
    [Column(TypeName = "varchar(70)")]
    public string Titulo { get; set; } = string.Empty;
    [Column(TypeName = "varchar(255)")]
    public string Conteudo { get; set; } = string.Empty;
    [Column(TypeName = "datetime")]
    public DateTime DataCriacao { get; set; } = DateTime.Now;
    public int? EstoqueId { get; set; }
    public Estoque? Estoque { get; set; }
    public string AppUserId { get; set; }
    public AppUser AppUser { get; set; }
}
