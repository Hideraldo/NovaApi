using NovaApi.DTOs.Comentario;
using NovaApi.Models;

namespace NovaApi.Mappers
{
    public static class ComentarioMapper
    {
        public static ComentarioDto ToComentarioDto(this Comentario comentarioModel)
        {
            return new ComentarioDto
            {
                Id = comentarioModel.Id,
                Titulo = comentarioModel.Titulo,
                Conteudo = comentarioModel.Conteudo,
                DataCriacao = comentarioModel.DataCriacao,
                CreatedBy = comentarioModel.AppUser.UserName,
                EstoqueId = comentarioModel.EstoqueId
            };
        }
        public static Comentario ToComentarioFromCreateDto(this CreateComentarioRequestDto comentarioDto, int estoqueId)
        {
            return new Comentario
            {
                Titulo = comentarioDto.Titulo,
                Conteudo = comentarioDto.Conteudo,
                EstoqueId = estoqueId
            };
        }
        public static Comentario ToComentarioFromUpdateDto(this UpdateComentarioRequestDto comentarioDto)
        {
            return new Comentario
            {
                Titulo = comentarioDto.Titulo,
                Conteudo = comentarioDto.Conteudo,
            };
        }
    }
}
