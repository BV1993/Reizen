using Microsoft.AspNetCore.Mvc;
using ReizenData.Models;
using ReizenData.Repositories;
using ReizenServices;

namespace ReizenWeb.Controllers;

public class WerelddeelController : Controller
{
    private readonly WerelddeelService _werelddeelService;
    private readonly LandService _landService;
    public WerelddeelController(
        WerelddeelService werelddeelService,
        LandService landService
    )
    {
        _werelddeelService = werelddeelService;
        _landService = landService;
    }

    public IActionResult Index(int werelddeelId)
    {
        ViewBag.Werelddeel = _werelddeelService.Get(werelddeelId).Naam;
        return View(_landService.GetLandenVanWerelddeel(werelddeelId));
    }
}
