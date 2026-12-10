using System.Diagnostics;
using ClinicaVet.Application.Services;
using ClinicaVet.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVet.Web.Controllers;

public class HomeController : Controller
{
    private readonly ITutorService _tutorService;
    private readonly IAnimalService _animalService;

    public HomeController(ITutorService tutorService, IAnimalService animalService)
    {
        _tutorService = tutorService;
        _animalService = animalService;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalTutores = (await _tutorService.ListarAsync()).Count();
        ViewBag.TotalAnimais = (await _animalService.ListarAsync()).Count();
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
