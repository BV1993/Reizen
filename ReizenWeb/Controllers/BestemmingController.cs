using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client.NativeInterop;
using ReizenServices;

namespace ReizenWeb.Controllers;

public class BestemmingController(
    BestemmingService bestemmingService,
    ReisService reisService
):Controller
{
    public IActionResult Index(string code)
    {
        ViewBag.Plaats = bestemmingService.Get(code).Plaats;
        return View(reisService.GetReizenVanBestemming(code));
    }
}
