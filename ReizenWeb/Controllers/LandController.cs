using Microsoft.AspNetCore.Mvc;
using ReizenData.Models;
using ReizenServices;

namespace ReizenWeb.Controllers;

public class LandController(
    LandService landService,
    BestemmingService bestemmingService
):Controller
{public IActionResult Index(int landId)
    {
        ViewBag.Land = landService.Get(landId).Naam;
        return View(bestemmingService.GetBestemmingenVanLand(landId));
    }
}
