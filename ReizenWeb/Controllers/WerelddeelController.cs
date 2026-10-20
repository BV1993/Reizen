using Microsoft.AspNetCore.Mvc;
using ReizenData.Models;
using ReizenData.Repositories;
using ReizenServices;

namespace ReizenWeb.Controllers;

public class WerelddeelController(
    WerelddeelService werelddeelService,
    LandService landService
):Controller
{
    public IActionResult Index(int werelddeelId)
    {
        ViewBag.Werelddeel = werelddeelService.Get(werelddeelId).Naam;
        return View(landService.GetLandenVanWerelddeel(werelddeelId));
    }
}
