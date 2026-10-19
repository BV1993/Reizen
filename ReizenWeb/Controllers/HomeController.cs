using Azure.Core.Serialization;
using Microsoft.AspNetCore.Mvc;
using ReizenData.Models;
using ReizenServices;
using ReizenWeb.Models;
using System.Diagnostics;
using System.Text.Json;

namespace ReizenWeb.Controllers;

public class HomeController : Controller
{
    private readonly WerelddeelService _werelddeelService;
    private readonly LandService _landService;
    private readonly BestemmingService _bestemmingService;
    private readonly ReisService _reisService;
    private readonly KlantService _klantService;
    private readonly BoekingService _boekingService;
    public HomeController(
        WerelddeelService werelddeelService,
        LandService landService,
        BestemmingService bestemmingService,
        ReisService reisService,
        KlantService klantService,
        BoekingService boekingService
    )
    {
        _werelddeelService = werelddeelService;
        _landService = landService;
        _bestemmingService = bestemmingService;
        _reisService = reisService;
        _klantService = klantService;
        _boekingService = boekingService;
    }

    public IActionResult Index()
    {
        return View(_werelddeelService.GetAll());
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
