using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Web.Models.Api;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers.Api;

/// <summary>
/// API REST da entidade filha (Livro). Rota base: api/livros
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LivrosController : ControllerBase
{
    private readonly ILivroService _livroService;

    public LivrosController(ILivroService livroService)
    {
        _livroService = livroService;
    }

    /// <summary>GET /api/livros — lista todos os livros.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<LivroResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LivroResponse>>> Listar()
    {
        var livros = await _livroService.ListarAsync();
        return Ok(livros.Select(LivroResponse.DeEntidade));
    }

    /// <summary>GET /api/livros/{id} — busca um livro pelo Id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LivroResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LivroResponse>> ObterPorId(int id)
    {
        try
        {
            var livro = await _livroService.ObterPorIdAsync(id);
            return Ok(LivroResponse.DeEntidade(livro));
        }
        catch (EntidadeNaoEncontradaException ex)
        {
            return NotFound(new ErroResponse(ex.Message));
        }
    }

    /// <summary>POST /api/livros — cria um livro (201 Created).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(LivroResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LivroResponse>> Criar([FromBody] LivroRequest request)
    {
        try
        {
            var livro = await _livroService.CriarAsync(request.ParaEntidade());
            var resposta = LivroResponse.DeEntidade(livro);
            return CreatedAtAction(nameof(ObterPorId), new { id = resposta.Id }, resposta);
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new ErroResponse(ex.Message));
        }
    }

    /// <summary>PUT /api/livros/{id} — atualiza um livro existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(LivroResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LivroResponse>> Atualizar(int id, [FromBody] LivroRequest request)
    {
        try
        {
            var livro = await _livroService.AtualizarAsync(id, request.ParaEntidade());
            return Ok(LivroResponse.DeEntidade(livro));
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

    /// <summary>DELETE /api/livros/{id} — remove um livro (204 No Content).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErroResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        try
        {
            await _livroService.ExcluirAsync(id);
            return NoContent();
        }
        catch (EntidadeNaoEncontradaException ex)
        {
            return NotFound(new ErroResponse(ex.Message));
        }
    }
}
