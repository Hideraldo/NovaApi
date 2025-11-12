using Microsoft.EntityFrameworkCore;
using NovaApi.Data;
using NovaApi.Interfaces;
using NovaApi.Models;

namespace NovaApi.Repository;

public class ComentarioRepository : IComentarioRepository
{
    private readonly ApplicationDBContext _context;

    public ComentarioRepository(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<Comentario> CreateAsync(Comentario comentarioModel)
    {
        await _context.Comentarios.AddAsync(comentarioModel);
        await _context.SaveChangesAsync();
        return comentarioModel;
    }

    public async Task<Comentario?> DeleteAsync(int id)
    {
        var comentarioModel = await _context.Comentarios.FirstOrDefaultAsync(e => e.Id == id);
        if (comentarioModel == null)
            return null!;
        _context.Comentarios.Remove(comentarioModel);
        await _context.SaveChangesAsync();
        return comentarioModel;
    }

    public async Task<List<Comentario>> GetAllAsync()
    {
        return await _context.Comentarios.Include(a => a.AppUser).ToListAsync();
    }

    public async Task<Comentario?> GetByIdAsync(int id)
    {
        return await _context.Comentarios.Include(a => a.AppUser).FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Comentario?> UpdateAsync(int id, Comentario comentarioModel)
    {
        var existComentario = await _context.Comentarios.FindAsync(id);

        if (existComentario == null)
            return null!;

        existComentario.Titulo = comentarioModel.Titulo;
        existComentario.Conteudo = comentarioModel.Conteudo;

        await _context.SaveChangesAsync();
        return existComentario;
    }
}
