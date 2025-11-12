using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NovaApi.Extensions;
using NovaApi.Interfaces;
using NovaApi.Models;

namespace NovaApi.Controllers
{
    [Route("api/portfolio")]
    [ApiController]
    public class PortfolioController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IEstoqueRepositoy _estoqueRep;
        private readonly IPortfolioRepository _portfolioRep;

        public PortfolioController(UserManager<AppUser> userManager, IEstoqueRepositoy estoqueRep, IPortfolioRepository portfolioRep)
        {
            _userManager = userManager;
            _estoqueRep = estoqueRep;
            _portfolioRep = portfolioRep;
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetUserPortfolio()
        {
            var userName = User.GetUserName();
            var appUser = await _userManager.FindByNameAsync(userName);
            var userPortfolio = await _portfolioRep.GetUserPortfolio(appUser);
            return Ok(userPortfolio);
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddToPortfolio(string symbol)
        {
            var userName = User.GetUserName();
            var appUser = await _userManager.FindByNameAsync(userName);
            var estoque = await _estoqueRep.GetEstoqueBySymbol(symbol);

            if(estoque == null)
                return BadRequest("Estoque não existe.");

            var userPortfolio = await _portfolioRep.GetUserPortfolio(appUser);

            if(userPortfolio.Any(e => e.Symbol.ToLower() == symbol.ToLower()))
                return BadRequest("Estoque já está no portfólio.");

            var portFolioModel = new Portfolio
            {
                AppUserId = appUser.Id,
                EstoqueId = estoque.Id
            };

            await _portfolioRep.CreateAsync(portFolioModel);

            if(portFolioModel is null)
                return StatusCode(500, "Não foi possível adicionar o estoque ao portfólio.");

            return Created();
        }
        [HttpDelete]
        [Authorize]
        public async Task<IActionResult> DeletePortfolio(string symbol)
        {
            var userName = User.GetUserName();
            var appUser = await _userManager.FindByNameAsync(userName);
            var userPortfolio = await _portfolioRep.GetUserPortfolio(appUser);
            var filteredEstoque = userPortfolio.Where(s => s.Symbol.ToLower() == symbol.ToLower()).ToList();

            if(filteredEstoque.Count() == 1)
            {
                await _portfolioRep.DeletePortfolio(appUser, symbol);
                return Ok();
            }
            else
            {
                return BadRequest("Estoque não contém o portfolio!");
            }
        }
    }
}
