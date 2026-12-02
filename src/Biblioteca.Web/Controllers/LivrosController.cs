using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Biblioteca.Web.Controllers;

/// <summary>
/// CRUD MVC (Razor) da entidade filha: Livro.
/// </summary>
public class LivrosController : Controller
{
    private readonly ILivroService _livroService;
    private readonly IAutorService _autorService;

    public LivrosController(ILivroService livroService, IAutorService autorService)
    {
        _livroService = livroService;
        _autorService = autorService;
    }

    // GET: /Livros
    public async Task<IActionResult> Index()
    {
        // O repositório usa .Include(l => l.Autor) para exibir o nome do autor
        var livros = await _livroService.ListarAsync();
        return View(livros);
    }

    // GET: /Livros/Create
    public async Task<IActionResult> Create()
    {
        await CarregarAutoresAsync();
        return View(new LivroFormViewModel { AnoPublicacao = DateTime.Today.Year });
    }

    // POST: /Livros/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LivroFormViewModel viewModel)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var livro = await _livroService.CriarAsync(viewModel.ParaEntidade());
                TempData["Sucesso"] = $"Livro \"{livro.Titulo}\" cadastrado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarAutoresAsync(viewModel.AutorId);
        return View(viewModel);
    }

    // GET: /Livros/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var livro = await _livroService.ObterPorIdAsync(id);
            await CarregarAutoresAsync(livro.AutorId);
            return View(LivroFormViewModel.DeEntidade(livro));
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
    }

    // POST: /Livros/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LivroFormViewModel viewModel)
    {
        if (id != viewModel.Id)
            return BadRequest();

        if (ModelState.IsValid)
        {
            try
            {
                var livro = await _livroService.AtualizarAsync(id, viewModel.ParaEntidade());
                TempData["Sucesso"] = $"Livro \"{livro.Titulo}\" atualizado com sucesso.";
                return RedirectToAction(nameof(Index));
            }
            catch (EntidadeNaoEncontradaException)
            {
                return NotFound();
            }
            catch (RegraNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }

        await CarregarAutoresAsync(viewModel.AutorId);
        return View(viewModel);
    }

    // GET: /Livros/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var livro = await _livroService.ObterPorIdAsync(id);
            return View(livro);
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
    }

    // POST: /Livros/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _livroService.ExcluirAsync(id);
            TempData["Sucesso"] = "Livro excluído com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
    }

    /// <summary>Preenche o SelectList usado no &lt;select&gt; de autores.</summary>
    private async Task CarregarAutoresAsync(int? autorSelecionadoId = null)
    {
        var autores = await _autorService.ListarAsync();
        ViewBag.Autores = new SelectList(autores, "Id", "Nome", autorSelecionadoId);
    }
}
