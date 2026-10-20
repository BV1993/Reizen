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
    public IActionResult Index(int reisId)
    {
        var reis = reisService.Get(reisId);
        return View(new ZoekKlantViewModel()
        {
            ReisId = reis.Id,
            Bestemming = bestemmingService.Get(reis.Bestemmingcode).Plaats,
            Vertrek = reis.Vertrek,
            AantalDagen = reis.AantalDagen,
            PrijsPerPersoon = reis.PrijsPerPersoon
        });
    }

    [HttpGet]
    public IActionResult KlantZoeken(ZoekKlantViewModel model)
    {
        if (this.ModelState.IsValid)
        {
            model.Klanten = klantService.GetKlantenMetInFamilienaam(model.Zoekterm);
        }
        return View(nameof(Index), model);
    }
}
