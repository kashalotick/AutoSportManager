using AutoSportManager.Web.Data;
using AutoSportManager.Web.Models;
using AutoSportManager.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoSportManager.Web.Controllers;

[Authorize(Roles = Roles.Team)]
public class TeamController(IDriverService drivers) : AppController
{
    public async Task<IActionResult> Index()
    {
        var team = await drivers.GetTeamOfUserAsync(CurrentUserId!);
        if (team == null)
            return StatusCode(StatusCodes.Status403Forbidden);

        var teamDrivers = await drivers.SearchAsync(team.ChampionshipId, null, team.Id);
        return View(new TeamProfilePage(team, teamDrivers));
    }

    [HttpGet]
    public IActionResult AddDriver() => View("DriverForm", new DriverForm());

    [HttpPost]
    public async Task<IActionResult> AddDriver(DriverForm form)
    {
        if (!ModelState.IsValid)
            return View("DriverForm", form);

        var result = await drivers.CreateAsync(CurrentUserId!, ToInput(form));
        if (ErrorResult(result) is { } error)
            return error;
        if (!result.Succeeded)
        {
            AddErrors(result);
            return View("DriverForm", form);
        }

        Flash("Driver added.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> EditDriver(int id)
    {
        var driver = await drivers.GetAsync(id);
        if (driver == null)
            return NotFound();
        if (driver.Team?.UserId != CurrentUserId)
            return StatusCode(StatusCodes.Status403Forbidden);

        ViewData["DriverId"] = id;
        return View("DriverForm", new DriverForm
        {
            FirstName = driver.FirstName,
            LastName = driver.LastName,
            Country = driver.Country,
            RaceNumber = driver.RaceNumber,
        });
    }

    [HttpPost]
    public async Task<IActionResult> EditDriver(int id, DriverForm form)
    {
        ViewData["DriverId"] = id;
        if (!ModelState.IsValid)
            return View("DriverForm", form);

        var result = await drivers.UpdateAsync(CurrentUserId!, id, ToInput(form));
        if (ErrorResult(result) is { } error)
            return error;
        if (!result.Succeeded)
        {
            AddErrors(result);
            return View("DriverForm", form);
        }

        Flash("Driver saved.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteDriver(int id)
    {
        var result = await drivers.DeleteAsync(CurrentUserId!, id);
        if (ErrorResult(result) is { } error)
            return error;

        if (result.Succeeded)
            Flash("Driver deleted.");
        else
            FlashError(string.Join(" ", result.Errors.Values));
        return RedirectToAction(nameof(Index));
    }

    private static DriverInput ToInput(DriverForm form) =>
        new(form.FirstName, form.LastName, form.Country, form.RaceNumber!.Value);
}
