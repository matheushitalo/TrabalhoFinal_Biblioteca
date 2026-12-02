using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Web.Models.Api;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers.Api;

/// <summary>
/// API REST da entidade pai (Autor) — opcional no enunciado. Rota base: api/autores
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AutoresController : ControllerBase
{
    private readonly IAutorService _autorService;

    public AutoresController(IAutorService autorService)
    {
        _autorService = autorService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AutorResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AutorResponse>>> Listar()
    {
        var autores = await _autorService.ListarAsync();
        return Ok(autores.Select(AutorResponse.DeEntidade));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AutorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AutorResponse>> ObterPorId(int id)
    {
        try
        {
            var autor = await _autorService.ObterPorIdAsync(id);
            return Ok(AutorResponse.DeEntidade(autor));
        }
        catch (EntidadeNaoEncontradaException ex)
        {
            return NotFound(new ErroResponse(ex.Message));
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(AutorResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AutorResponse>> Criar([FromBody] AutorRequest request)
    {
        try
        {
            var autor = await _autorService.CriarAsync(request.ParaEntidade());
            var resposta = AutorResponse.DeEntidade(autor);
            return CreatedAtAction(nameof(ObterPorId), new { id = resposta.Id }, resposta);
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new ErroResponse(ex.Message));
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(AutorResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AutorResponse>> Atualizar(int id, [FromBody] AutorRequest request)
    {
        try
        {
            var autor = await _autorService.AtualizarAsync(id, request.ParaEntidade());
            return Ok(AutorResponse.DeEntidade(autor));
        }
        catch (EntidadeNaoEncontradaException ex)
        {
            return NotFound(new ErroResponse(ex.Message));
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new ErroResponse(ex.Message));
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        try
        {
            await _autorService.ExcluirAsync(id);
            return NoContent();
        }
        catch (EntidadeNaoEncontradaException ex)
        {
            return NotFound(new ErroResponse(ex.Message));
        }
        catch (RegraNegocioException ex)
        {
            // Regra: não excluir autor com livros vinculados
            return BadRequest(new ErroResponse(ex.Message));
        }
    }
}
