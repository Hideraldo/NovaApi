using Microsoft.EntityFrameworkCore;
using NovaApi.Data;
using NovaApi.DTOs.Estoque;
using NovaApi.Helpers;
using NovaApi.Interfaces;
using NovaApi.Models;

namespace NovaApi.Repository
{
    public class EstoqueRepository : IEstoqueRepositoy
    {
        private readonly ApplicationDBContext _context;

        public EstoqueRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<Estoque>> GetAllAsync(QueryObject query)
        {
            var estoques = _context.Estoques.Include(c => c.Comentarios).ThenInclude(a => a.AppUser).AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Symbol))
            {
                estoques = estoques.Where(e => e.Symbol.Contains(query.Symbol));
            }

            if (!string.IsNullOrWhiteSpace(query.NomeEmpresa))
            {
                estoques = estoques.Where(e => e.NomeEmpresa.Contains(query.NomeEmpresa));
            }

            if(!string.IsNullOrWhiteSpace(query.SortBy))
            {
                switch (query.SortBy.ToLower())
                {
                    case "symbol":
                        estoques = query.IsDescending ? estoques.OrderByDescending(e => e.Symbol) : estoques.OrderBy(e => e.Symbol);
                        break;
                    case "nomeempresa":
                        estoques = query.IsDescending ? estoques.OrderByDescending(e => e.NomeEmpresa) : estoques.OrderBy(e => e.NomeEmpresa);
                        break;
                    case "valor":
                        estoques = query.IsDescending ? estoques.OrderByDescending(e => e.Valor) : estoques.OrderBy(e => e.Valor);
                        break;
                    case "marketcap":
                        estoques = query.IsDescending ? estoques.OrderByDescending(e => e.MarketCap) : estoques.OrderBy(e => e.MarketCap);
                        break;
                    default:
                        break;
                }
            }

            var skip = (query.PageNumber - 1) * query.PageSize;

            return await estoques.Skip(skip).Take(query.PageSize).ToListAsync();
        }

        public async Task<Estoque?> GetByIdAsync(int id)
        {
            return await _context.Estoques.Include(c => c.Comentarios).FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Estoque> CreateAsync(Estoque estoqueModel)
        {
            await _context.Estoques.AddAsync(estoqueModel);
            await _context.SaveChangesAsync();
            return estoqueModel;
        }

        public async Task<Estoque?> UpdateAsync(int id, UpdateEstoqueRequestDto estoqueDto)
        {
            var existEstoque = await _context.Estoques.FirstOrDefaultAsync(e => e.Id == id);

            if (existEstoque == null)
                return null;

            existEstoque.Symbol = estoqueDto.Symbol;
            existEstoque.NomeEmpresa = estoqueDto.NomeEmpresa;
            existEstoque.Valor = estoqueDto.Valor;
            existEstoque.UltDividendo = estoqueDto.UltDividendo;
            existEstoque.Industria = estoqueDto.Industria;
            existEstoque.MarketCap = estoqueDto.MarketCap;

            await _context.SaveChangesAsync();
            return existEstoque;
        }

        public async Task<Estoque> DeleteAsync(int id)
        {
            var estoqueModel = await _context.Estoques.FirstOrDefaultAsync(e => e.Id == id);
            if (estoqueModel == null)
                return null;

            _context.Estoques.Remove(estoqueModel);
            await _context.SaveChangesAsync();
            return estoqueModel;
        }

        public Task<bool> EstoqueExiste(int id)
        {
            return _context.Estoques.AnyAsync(e => e.Id == id);
        }

        public async Task<Estoque?> GetEstoqueBySymbol(string symbol)
        {
            return await _context.Estoques.FirstOrDefaultAsync(e => e.Symbol == symbol);
        }
    }
}