using NovaApi.Models;

namespace NovaApi.Interfaces;

public interface IPortfolioRepository
{
    Task<List<Estoque>> GetUserPortfolio(AppUser user);
    Task<Portfolio> CreateAsync(Portfolio portfolio);
    Task<Portfolio> DeletePortfolio(AppUser appUser, string symbol);
}
