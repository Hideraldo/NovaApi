using NovaApi.DTOs.Estoque;
using NovaApi.Models;

namespace NovaApi.Mappers
{
    public static class EstoqueMapper
    {
        public static EstoqueDto ToEstoqueDto(this Estoque estoqueModel)
        {
            return new EstoqueDto
            {
                Id = estoqueModel.Id,
                Symbol = estoqueModel.Symbol,
                NomeEmpresa = estoqueModel.NomeEmpresa,
                Valor = estoqueModel.Valor,
                UltDividendo = estoqueModel.UltDividendo,
                Industria = estoqueModel.Industria,
                MarketCap = estoqueModel.MarketCap,
                Comentarios = estoqueModel.Comentarios.Select(c => c.ToComentarioDto()).ToList()
            };
        }

        public static Estoque ToEstoqueFromCreateDto(this CreateEstoqueRequestDto estoqueDto)
        {
            return new Estoque
            {
                Symbol = estoqueDto.Symbol,
                NomeEmpresa = estoqueDto.NomeEmpresa,
                Valor = estoqueDto.Valor,
                UltDividendo = estoqueDto.UltDividendo,
                Industria = estoqueDto.Industria,
                MarketCap = estoqueDto.MarketCap
            };
        }
    }
}
