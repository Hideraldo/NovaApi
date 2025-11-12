using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NovaApi.DTOs.Comentario
{
    public class CreateComentarioRequestDto
    {
        [Required]
        [MinLength(5, ErrorMessage ="Título tem que ter mais de cinco caracteres.")]
        [MaxLength(70, ErrorMessage = "Título não pode ter mais de setenta caracteres.")]
        public string Titulo { get; set; } = string.Empty;
        [Required]
        [MinLength(10, ErrorMessage = "Conteúdo tem que ter mais de dez caracteres.")]
        [MaxLength(255, ErrorMessage = "Conteúdo não pode ter mais de duzentos e cinquenta e cinco caracteres.")]
        public string Conteudo { get; set; } = string.Empty;
    }
}
