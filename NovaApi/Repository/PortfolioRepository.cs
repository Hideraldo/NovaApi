using Microsoft.EntityFrameworkCore;
using NovaApi.Data;
using NovaApi.Interfaces;
using NovaApi.Models;

namespace NovaApi.Repository
{
    public class PortfolioRepository : IPortfolioRepository
    {
        private readonly ApplicationDBContext _context;

        public PortfolioRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<Portfolio> CreateAsync(Portfolio portfolio)
        {
            await _context.Portfolios.AddAsync(portfolio);
            await _context.SaveChangesAsync();
            return portfolio;
        }

        public async Task<Portfolio> DeletePortfolio(AppUser appUser, string symbol)
        {
            var portfolioModel = await _context.Portfolios.FirstOrDefaultAsync(
                p => p.AppUserId == appUser.Id && p.Estoque.Symbol.ToLower() == symbol.ToLower());

            if (portfolioModel == null)
                return null;

            _context.Portfolios.Remove(portfolioModel);
            await _context.SaveChangesAsync();
            return portfolioModel;
        }

        public async Task<List<Estoque>> GetUserPortfolio(AppUser user)
        {
            return await _context.Portfolios
                .Where(p => p.AppUserId == user.Id)
                .Select(estoque => new Estoque
                {
                    Id = estoque.Estoque.Id,
                    Symbol = estoque.Estoque.Symbol,
                    NomeEmpresa = estoque.Estoque.NomeEmpresa,
                    Valor = estoque.Estoque.Valor,
                    UltDividendo = estoque.Estoque.UltDividendo,
                    Industria = estoque.Estoque.Industria,
                    MarketCap = estoque.Estoque.MarketCap

                }).ToListAsync();
        }
    }
}
