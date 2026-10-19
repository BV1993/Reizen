using Microsoft.AspNetCore.Mvc;
using ReizenData.Models;
using ReizenServices;
using ReizenWeb.Models;

namespace ReizenWeb.Controllers;

public class BoekenController : Controller
{private readonly BestemmingService _bestemmingService;
    private readonly ReisService _reisService;
    private readonly KlantService _klantService;
    private readonly BoekingService _boekingService;
    public BoekenController(
        BestemmingService bestemmingService,
        ReisService reisService,
        KlantService klantService,
        BoekingService boekingService
    )
    {
        _bestemmingService = bestemmingService;
        _reisService = reisService;
        _klantService = klantService;
        _boekingService = boekingService;
    }

    public IActionResult Index(int reisId, int klantId)
    {
        Reis reis = _reisService.Get(reisId);
        Klant klant = _klantService.Get(klantId);
        return View(new BoekReisViewModel()
        {
            ReisId = reisId,
            KlantId = klantId,
            Bestemming = _bestemmingService.Get(reis.Bestemmingcode).Plaats,
            Vertrek = reis.Vertrek,
            AantalDagen = reis.AantalDagen,
            PrijsPerPersoon = reis.PrijsPerPersoon,
            KlantNaam = $"{klant.Voornaam} {klant.Familienaam}",
            KlantAdres = klant.Adres,
            KlantWoonplaats = $"{klant.Woonplaats.Postcode} {klant.Woonplaats.Naam}"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult BoekenVerwerking(BoekReisViewModel model)
    {
        if (this.ModelState.IsValid)
        {
            int boekingId = _boekingService.Add(
                model.ReisId,
                model.KlantId,
                DateOnly.FromDateTime(DateTime.Now),
                model.AantalVolwassenen,
                model.AantalKinderen,
                model.AnnulatieVerzekering
            );
            _reisService.AddReizigers(model.ReisId, model.AantalVolwassenen, model.AantalKinderen);
            return RedirectToAction(nameof(BoekenSuccesvol), new { boekingId = boekingId });
        }
        return View(nameof(Index), model);
    }

    public IActionResult BoekenSuccesvol(int boekingId)
    {
        return View(boekingId);
    }
}
