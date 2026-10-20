using Azure.Core.Serialization;
using Microsoft.AspNetCore.Mvc;
using ReizenData.Models;
using ReizenServices;
using ReizenWeb.Models;
using System.Diagnostics;
using System.Text.Json;

namespace ReizenWeb.Controllers;

public class HomeController(WerelddeelService werelddeelService) : Controller
{
    private readonly WerelddeelService _werelddeelService;
    public HomeController(WerelddeelService werelddeelService)
    {
        _werelddeelService = werelddeelService;
    }

    public IActionResult Index()
    {
        return View(_werelddeelService.GetAll());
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
