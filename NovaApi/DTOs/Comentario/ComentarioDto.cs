namespace NovaApi.DTOs.Comentario;

public class ComentarioDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Conteudo { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; } = DateTime.Now;
    public string CreatedBy { get; set; } = string.Empty;
    public int? EstoqueId { get; set; }
}
