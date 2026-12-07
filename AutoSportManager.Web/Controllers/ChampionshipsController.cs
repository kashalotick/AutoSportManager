using AutoSportManager.Web.Models;
using AutoSportManager.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoSportManager.Web.Controllers;

public class ChampionshipsController(
    IChampionshipService championships,
    IDriverService drivers,
    IStandingsService standings) : AppController
{
    public async Task<IActionResult> Details(int id)
    {
        var championship = await championships.GetAsync(id);
        if (championship == null)
            return NotFound();

        return View(new ChampionshipPage(championship, IsOwner: championship.OwnerId == CurrentUserId));
    }

    public async Task<IActionResult> Drivers(int id, string? q, int? teamId)
    {
        var championship = await championships.GetAsync(id);
        if (championship == null)
            return NotFound();

        var found = await drivers.SearchAsync(id, q, teamId);
        return View(new DriversPage(championship, found, q, teamId));
    }

    public async Task<IActionResult> Standings(int id)
    {
        var championship = await championships.GetAsync(id);
        if (championship == null)
            return NotFound();

        return View(new StandingsPage(
            championship,
            await standings.GetDriverStandingsAsync(id),
            await standings.GetTeamStandingsAsync(id)));
    }
}
