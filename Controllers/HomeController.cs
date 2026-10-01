using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using InffoEventos.Models;
using InffoEventos.ViewModels;

namespace InffoEventos.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IHomeService _homeService;
    private  readonly IGeorefService _georefService;

    public HomeController(ILogger<HomeController> logger,
     IHomeService homeService,
     IGeorefService georefService)
    {
        _logger = logger;
        _homeService = homeService;
        _georefService = georefService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var resultado = await _homeService.ObtenerEventosPublicadosAsync(null,null,null);

        if (!resultado.Exito)
        {
            return View(new HomeIndexVM());
        }

        return View(resultado.Datos);
    }
    [HttpGet]
    public async Task<IActionResult> Filtrar(int? idTipoEvento,
    string? provincia,
    string? localidad)
    {
        var resultado = await _homeService.ObtenerEventosPublicadosAsync(idTipoEvento,
        provincia,
        localidad);

        if (resultado.Datos == null ||!resultado.Exito )
        {
            ModelState.AddModelError(
                "",
                resultado.Mensaje!
            );

            return PartialView("Home/_TablaEventos", new HomeIndexVM());
        }

        return PartialView("Home/_TablaEventos", resultado.Datos);
    }
    [HttpGet]
    public async Task<IActionResult> ObtenerLocalidades(string provincia)
    {
         if (string.IsNullOrWhiteSpace(provincia))
        {
            return BadRequest();
        }

        var localidades =
            await _georefService.ObtenerLocalidadesAsync(provincia);

        return Json(localidades);
        }
    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult ComoFunciona()
    {
        return View();
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
