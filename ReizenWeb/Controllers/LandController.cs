using Microsoft.AspNetCore.Mvc;
using ReizenData.Models;
using ReizenServices;

namespace ReizenWeb.Controllers;

public class LandController : Controller
{
    private readonly LandService _landService;
    private readonly BestemmingService _bestemmingService;
    public LandController(
        LandService landService,
        BestemmingService bestemmingService
    )
    {
        _landService = landService;
        _bestemmingService = bestemmingService;
    }

    public IActionResult Index(int landId)
    {
        ViewBag.Land = _landService.Get(landId).Naam;
        return View(_bestemmingService.GetBestemmingenVanLand(landId));
    }
}
