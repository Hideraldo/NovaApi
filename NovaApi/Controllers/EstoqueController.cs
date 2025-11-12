using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovaApi.Data;
using NovaApi.DTOs.Estoque;
using NovaApi.Helpers;
using NovaApi.Interfaces;
using NovaApi.Mappers;

namespace NovaApi.Controllers;

[Route("api/Estoque")]
[ApiController]
public class EstoqueController : ControllerBase
{
    private readonly ApplicationDBContext _context;
    private readonly IEstoqueRepositoy _estoqueRep;

    public EstoqueController(ApplicationDBContext context, IEstoqueRepositoy estoqueRep)
    {
        _estoqueRep = estoqueRep;
        _context = context;
    }
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var estoques = await _estoqueRep.GetAllAsync(query);
        var estoquesDto = estoques.Select(e => e.ToEstoqueDto()).ToList();
        return Ok(estoquesDto);
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute]int id)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var estoque = await _estoqueRep.GetByIdAsync(id);
        if (estoque == null)
        {
            return NotFound();
        }
        return Ok(estoque.ToEstoqueDto());
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEstoqueRequestDto estoqueDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var estoqueModel = estoqueDto.ToEstoqueFromCreateDto();
        await _estoqueRep.CreateAsync(estoqueModel);
        return CreatedAtAction(nameof(GetById), new { id = estoqueModel.Id }, estoqueModel.ToEstoqueDto());
    }
    [HttpPut]
    [Route("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateEstoqueRequestDto updateestoqueDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var estoqueModel = await _estoqueRep.UpdateAsync(id, updateestoqueDto);

        if (estoqueModel == null)
            return NotFound();

        await _context.SaveChangesAsync();
        return Ok(estoqueModel.ToEstoqueDto());
    }
    [HttpDelete]
    [Route("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var estoqueModel = await _estoqueRep.DeleteAsync(id);

        if (estoqueModel == null)
            return NotFound();
        
        return NoContent();
    }
}
