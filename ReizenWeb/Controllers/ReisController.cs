using Microsoft.AspNetCore.Mvc;
using ReizenData.Models;
using ReizenServices;
using ReizenWeb.Models;

namespace ReizenWeb.Controllers;

public class ReisController(
    BestemmingService bestemmingService,
    ReisService reisService,
    KlantService klantService
):Controller
{
    public async Task<IActionResult> Index(int reisId)
    {
        var reis = await reisService.Get(reisId);
        return View(new ZoekKlantViewModel()
        {
            ReisId = reis.Id,
            Bestemming = (await bestemmingService.Get(reis.Bestemmingcode)).Plaats,
            Vertrek = reis.Vertrek,
            AantalDagen = reis.AantalDagen,
            PrijsPerPersoon = reis.PrijsPerPersoon
        });
    }

    [HttpGet]
    public async Task<IActionResult> KlantZoeken(ZoekKlantViewModel model)
    {
        if (this.ModelState.IsValid)
        {
            model.Klanten = await klantService.GetKlantenMetInFamilienaam(model.Zoekterm);
        }
        return View(nameof(Index), model);
    }
}
