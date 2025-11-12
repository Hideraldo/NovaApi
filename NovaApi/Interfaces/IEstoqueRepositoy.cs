using NovaApi.DTOs.Estoque;
using NovaApi.Helpers;
using NovaApi.Models;

namespace NovaApi.Interfaces;

public interface IEstoqueRepositoy
{
    Task<List<Estoque>> GetAllAsync(QueryObject query);
    Task<Estoque?> GetByIdAsync(int id);
    Task<Estoque?> GetEstoqueBySymbol(string symbol);
    Task<Estoque> CreateAsync(Estoque estoqueModel);
    Task<Estoque?> UpdateAsync(int id, UpdateEstoqueRequestDto estoqueDto);
    Task<Estoque> DeleteAsync(int id);
    Task<bool> EstoqueExiste(int id);
}
