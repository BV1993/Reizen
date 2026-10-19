using Azure.Core.Serialization;
using Microsoft.AspNetCore.Mvc;
using ReizenData.Models;
using ReizenServices;
using ReizenWeb.Models;
using System.Diagnostics;
using System.Text.Json;

namespace ReizenWeb.Controllers;

public class HomeController : Controller
{
    private readonly WerelddeelService _werelddeelService;
    private readonly LandService _landService;
    private readonly BestemmingService _bestemmingService;
    private readonly ReisService _reisService;
    private readonly KlantService _klantService;
    private readonly BoekingService _boekingService;
    public HomeController(
        WerelddeelService werelddeelService,
        LandService landService,
        BestemmingService bestemmingService,
        ReisService reisService,
        KlantService klantService,
        BoekingService boekingService
    )
    {
        _werelddeelService = werelddeelService;
        _landService = landService;
        _bestemmingService = bestemmingService;
        _reisService = reisService;
        _klantService = klantService;
        _boekingService = boekingService;
    }

    public IActionResult Index()
    {
        return View(_werelddeelService.GetAll());
    }

    public IActionResult Werelddeel(int werelddeelId)
    {
        ViewBag.Werelddeel = _werelddeelService.Get(werelddeelId).Naam;
        return View(_landService.GetLandenVanWerelddeel(werelddeelId));
    }

    public IActionResult Land(int landId)
    {
        ViewBag.Land = _landService.Get(landId).Naam;
        return View(_bestemmingService.GetBestemmingenVanLand(landId));
    }

    public IActionResult Bestemming(string code)
    {
        ViewBag.Plaats = _bestemmingService.Get(code).Plaats;
        return View(_reisService.GetReizenVanBestemming(code));
    }

    public IActionResult Reis(int reisId)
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
        return View(nameof(Reis), model);
    }

    public IActionResult Boeken(int reisId, int klantId)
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
        }) ;
    }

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
            return RedirectToAction(nameof(BoekenSuccesvol), new { boekingId = boekingId});
        }
        return View(nameof(Boeken), model);
    }

    public IActionResult BoekenSuccesvol(int boekingId)
    {
        return View(boekingId);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
