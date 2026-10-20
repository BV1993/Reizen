using Microsoft.AspNetCore.Mvc;
using ReizenServices;
using ReizenWeb.Models;

namespace ReizenWeb.Controllers;

public class ZoekBestemmingenController(BestemmingService bestemmingService) : Controller
{
    public IActionResult Index()
    {
        return View(new ZoekBestemmingViewModel());
    }

    [HttpGet]
    public async Task<IActionResult> ZoekBestemmingen(ZoekBestemmingViewModel model)
    {
        if (this.ModelState.IsValid)
        {
            model.Bestemmingen = await bestemmingService.GetBestemmingenMet(model.Zoekterm);
        }
        return View(nameof(Index), model);
    }
}
