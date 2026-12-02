using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers;

/// <summary>
/// CRUD MVC (Razor) da entidade pai: Autor.
/// </summary>
public class AutoresController : Controller
{
    private readonly IAutorService _autorService;

    public AutoresController(IAutorService autorService)
    {
        _autorService = autorService;
    }

    // GET: /Autores
    public async Task<IActionResult> Index()
    {
        var autores = await _autorService.ListarAsync();
        return View(autores);
    }

    // GET: /Autores/Create
    public IActionResult Create()
    {
        return View(new AutorFormViewModel());
    }

    // POST: /Autores/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AutorFormViewModel viewModel)
    {
        if (!ModelState.IsValid)
            return View(viewModel);

        try
        {
            var autor = await _autorService.CriarAsync(viewModel.ParaEntidade());
            TempData["Sucesso"] = $"Autor \"{autor.Nome}\" cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(viewModel);
        }
    }

    // GET: /Autores/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var autor = await _autorService.ObterPorIdAsync(id);
            return View(AutorFormViewModel.DeEntidade(autor));
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
    }

    // POST: /Autores/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AutorFormViewModel viewModel)
    {
        if (id != viewModel.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(viewModel);

        try
        {
            var autor = await _autorService.AtualizarAsync(id, viewModel.ParaEntidade());
            TempData["Sucesso"] = $"Autor \"{autor.Nome}\" atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(viewModel);
        }
    }

    // GET: /Autores/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var autor = await _autorService.ObterPorIdAsync(id);
            return View(autor);
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
    }

    // POST: /Autores/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _autorService.ExcluirAsync(id);
            TempData["Sucesso"] = "Autor excluído com sucesso.";
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            // Regra: autor com livros vinculados não pode ser excluído
            TempData["Erro"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
