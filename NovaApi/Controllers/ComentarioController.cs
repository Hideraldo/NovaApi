using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NovaApi.DTOs.Comentario;
using NovaApi.Extensions;
using NovaApi.Interfaces;
using NovaApi.Mappers;
using NovaApi.Models;

namespace NovaApi.Controllers
{
    [Route("api/comentario")]
    [ApiController]
    public class ComentarioController : ControllerBase
    {
        private readonly IComentarioRepository _comentarioRep;
        private readonly IEstoqueRepositoy _estoqueRep;
        private readonly UserManager<AppUser> _userManager;

        public ComentarioController(IComentarioRepository comentarioRep, IEstoqueRepositoy estoqueRep, UserManager<AppUser> userManager)
        {
            _comentarioRep = comentarioRep;
            _estoqueRep = estoqueRep;
            _userManager = userManager;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var comentarios = await _comentarioRep.GetAllAsync();
            var comentarioDto = comentarios.Select(c => c.ToComentarioDto());
            return Ok(comentarioDto);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var comentario = await _comentarioRep.GetByIdAsync(id);
            if (comentario == null)
            {
                return NotFound();
            }
            else 
            {
                return Ok(comentario);
            }
        }
        [HttpPost("{estoqueId:int}")]
        [Authorize]
        public async Task<IActionResult> Create([FromRoute] int estoqueId, [FromBody] CreateComentarioRequestDto comentarioDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!await _estoqueRep.EstoqueExiste(estoqueId))
                return BadRequest("Estoque não existe!");

            if (!User.Identity.IsAuthenticated)
                return Unauthorized("Usuário não autenticado");

            var userName = User.GetUserName();
            var appUser = await _userManager.FindByEmailAsync(userName);

            if (appUser == null)
                return Unauthorized("Usuário não encontrado");

            var comentarioModel = comentarioDto.ToComentarioFromCreateDto(estoqueId);
            comentarioModel.AppUserId = appUser.Id;

            await _comentarioRep.CreateAsync(comentarioModel);
            return CreatedAtAction(nameof(GetById), new { id = comentarioModel.Id }, comentarioModel.ToComentarioDto());
        }
        [HttpPut("{estoqueId:int}")]
        public async Task<IActionResult> Update([FromRoute]int estoqueId, [FromBody] UpdateComentarioRequestDto updateComentarioDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var comentarioModel = await _comentarioRep.UpdateAsync(estoqueId, updateComentarioDto.ToComentarioFromUpdateDto());

            if (comentarioModel == null)
                return NotFound("Comentário não encontrado!");

            return Ok(comentarioModel.ToComentarioDto());
        }
        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var comentarioModel = await _comentarioRep.DeleteAsync(id);

            if (comentarioModel == null)
                return NotFound("Comentário não existe!");

            return Ok(comentarioModel);
        }
    }
}
