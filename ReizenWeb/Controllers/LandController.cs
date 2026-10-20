using Microsoft.AspNetCore.Mvc;
using ReizenData.Models;
using ReizenServices;

namespace ReizenWeb.Controllers;

public class LandController(
    LandService landService,
    BestemmingService bestemmingService
):Controller
{public async Task<IActionResult> Index(int landId)
    {
        ViewBag.Land = (await landService.Get(landId)).Naam;
        return View(await bestemmingService.GetBestemmingenVanLand(landId));
    }
}
