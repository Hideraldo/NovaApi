using NovaApi.Models;

namespace NovaApi.Interfaces;

public interface IComentarioRepository
{
    Task<List<Comentario>> GetAllAsync();
    Task<Comentario> GetByIdAsync(int id);
    Task<Comentario> CreateAsync(Comentario comentarioModel);
    Task<Comentario?> UpdateAsync(int id, Comentario comentarioModel);
    Task<Comentario?> DeleteAsync(int id);
}
