using System.Diagnostics;
using Biblioteca.Application.Interfaces;
using Biblioteca.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers;

public class HomeController : Controller
{
    private readonly IAutorService _autorService;
    private readonly ILivroService _livroService;

    public HomeController(IAutorService autorService, ILivroService livroService)
    {
        _autorService = autorService;
        _livroService = livroService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalAutores = (await _autorService.ListarAsync()).Count();
        ViewBag.TotalLivros = (await _livroService.ListarAsync()).Count();
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
