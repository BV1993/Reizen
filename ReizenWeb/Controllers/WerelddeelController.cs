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
    public async Task<IActionResult> Index(int werelddeelId)
    {
        ViewBag.Werelddeel = (await werelddeelService.Get(werelddeelId)).Naam;
        return View(await landService.GetLandenVanWerelddeel(werelddeelId));
    }
}
