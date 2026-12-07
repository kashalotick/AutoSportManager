using AutoSportManager.Web.Data;
using AutoSportManager.Web.Models;
using AutoSportManager.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoSportManager.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminController(IChampionshipService championships) : AppController
{
    public async Task<IActionResult> Index() =>
        View(await championships.GetOwnedAsync(CurrentUserId!));

    [HttpGet]
    public IActionResult CreateChampionship() => View(new ChampionshipForm());

    [HttpPost]
    public async Task<IActionResult> CreateChampionship(ChampionshipForm form)
    {
        if (!ModelState.IsValid)
            return View(form);

        var result = await championships.CreateAsync(form.Name, CurrentUserId!);
        if (!result.Succeeded)
        {
            AddErrors(result);
            return View(form);
        }

        Flash("Championship created.");
        return RedirectToAction("Details", "Championships", new { id = result.CreatedId });
    }
}
