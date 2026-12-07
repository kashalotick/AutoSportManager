using System.Diagnostics;
using AutoSportManager.Web.Models;
using AutoSportManager.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoSportManager.Web.Controllers;

public class HomeController(IChampionshipService championships) : AppController
{
    public async Task<IActionResult> Index() => View(await championships.GetAllAsync());

    [Route("/Status/{code:int}")]
    public IActionResult Status(int code) => View(code);

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
