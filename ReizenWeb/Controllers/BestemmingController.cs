using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client.NativeInterop;
using ReizenServices;
using ReizenWeb.Models;

namespace ReizenWeb.Controllers;

public class BestemmingController(
    BestemmingService bestemmingService,
    ReisService reisService
):Controller
{
    public async Task<IActionResult> Index(string code)
    {
        ViewBag.Plaats = (await bestemmingService.Get(code)).Plaats;
        return View(await reisService.GetReizenVanBestemming(code));
    }

    public IActionResult ZoekBestemmingen()
    {
        return View(new ZoekBestemmingViewModel());
    }

    [HttpGet]
    public async Task<IActionResult> ZoekBestemmingenVerwerken(ZoekBestemmingViewModel model)
    {
        if (this.ModelState.IsValid)
        {
            model.Bestemmingen = await bestemmingService.GetBestemmingenMet(model.Zoekterm);
        }
        return View(nameof(ZoekBestemmingen), model);
    }
}
