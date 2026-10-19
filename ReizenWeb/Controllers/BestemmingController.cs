using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client.NativeInterop;
using ReizenServices;

namespace ReizenWeb.Controllers;

public class BestemmingController : Controller
{
    private readonly BestemmingService _bestemmingService;
    private readonly ReisService _reisService;
    public BestemmingController(
        BestemmingService bestemmingService,
        ReisService reisService
    )
    {
        _bestemmingService = bestemmingService;
        _reisService = reisService;
    }

    public IActionResult Index(string code)
    {
        ViewBag.Plaats = _bestemmingService.Get(code).Plaats;
        return View(_reisService.GetReizenVanBestemming(code));
    }
}
