using Microsoft.AspNetCore.Mvc;
using ReizenData.Models;
using ReizenServices;
using ReizenWeb.Models;

namespace ReizenWeb.Controllers;

public class ReisController : Controller
{
    private readonly BestemmingService _bestemmingService;
    private readonly ReisService _reisService;
    private readonly KlantService _klantService;
    public ReisController(
        BestemmingService bestemmingService,
        ReisService reisService,
        KlantService klantService
    )
    {
        _bestemmingService = bestemmingService;
        _reisService = reisService;
        _klantService = klantService;
    }

    public IActionResult Index(int reisId)
    {
        var reis = _reisService.Get(reisId);
        return View(new ZoekKlantViewModel()
        {
            ReisId = reis.Id,
            Bestemming = _bestemmingService.Get(reis.Bestemmingcode).Plaats,
            Vertrek = reis.Vertrek,
            AantalDagen = reis.AantalDagen,
            PrijsPerPersoon = reis.PrijsPerPersoon
        });
    }

    [HttpPost]
    public IActionResult KlantZoeken(ZoekKlantViewModel model)
    {
        if (this.ModelState.IsValid)
        {
            model.Klanten = _klantService.GetKlantenMetInFamilienaam(model.Zoekterm);
        }
        return View(nameof(Index), model);
    }
}
