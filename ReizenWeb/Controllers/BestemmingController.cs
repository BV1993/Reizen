using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client.NativeInterop;
using ReizenServices;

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
}
