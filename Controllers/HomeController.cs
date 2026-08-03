using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.Models;
using InffoEventos.ViewModels;

namespace InffoEventos.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IHomeService _homeService;

    public HomeController(ILogger<HomeController> logger, IHomeService homeService)
    {
        _logger = logger;
        _homeService = homeService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var resultado = await _homeService.ObtenerEventosPublicadosAsync();

        if (!resultado.Exito)
        {
            return View(new HomeIndexVM());
        }

        return View(resultado.Datos);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
