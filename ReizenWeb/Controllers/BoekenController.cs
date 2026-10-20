using Microsoft.AspNetCore.Mvc;
using ReizenData.Models;
using ReizenServices;
using ReizenWeb.Models;

namespace ReizenWeb.Controllers;

public class BoekenController(
    BestemmingService bestemmingService,
    ReisService reisService,
    KlantService klantService,
    BoekingService boekingService
):Controller
{
    public async Task<IActionResult> Index(int reisId, int klantId)
    {
        Reis reis = await reisService.Get(reisId);
        Klant klant =  await klantService.Get(klantId);
        return View(new BoekReisViewModel()
        {
            ReisId = reisId,
            KlantId = klantId,
            Bestemming = (await bestemmingService.Get(reis.Bestemmingcode)).Plaats,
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
    public async Task<IActionResult> BoekenVerwerking(BoekReisViewModel model)
    {
        if (this.ModelState.IsValid)
        {
            int boekingId = await boekingService.Add(
                model.ReisId,
                model.KlantId,
                DateOnly.FromDateTime(DateTime.Now),
                model.AantalVolwassenen,
                model.AantalKinderen,
                model.AnnulatieVerzekering
            );
            await reisService.AddReizigers(model.ReisId, model.AantalVolwassenen, model.AantalKinderen);
            return RedirectToAction(nameof(BoekenSuccesvol), new { boekingId = boekingId });
        }
        return View(nameof(Index), model);
    }

    public IActionResult BoekenSuccesvol(int boekingId)
    {
        return View(boekingId);
    }
}
