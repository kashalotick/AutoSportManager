using System.Globalization;
using AutoSportManager.Web.Data;
using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Domain;
using AutoSportManager.Web.Models;
using AutoSportManager.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoSportManager.Web.Controllers;

public class StagesController(
    IStageService stages,
    IChampionshipService championships,
    IDriverService drivers,
    IResultService results) : AppController
{
    public const string DateFormat = "dd.MM.yyyy";


    public async Task<IActionResult> Details(int id)
    {
        var stage = await stages.GetAsync(id);
        if (stage == null)
            return NotFound();

        var stageResults = await results.GetForStageAsync(id);
        return View(new StagePage(stage, stageResults, IsOwner: stage.Championship?.OwnerId == CurrentUserId));
    }


    [HttpGet, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(int championshipId)
    {
        var championship = await championships.GetAsync(championshipId);
        if (championship == null)
            return NotFound();
        if (championship.OwnerId != CurrentUserId)
            return StatusCode(StatusCodes.Status403Forbidden);

        return View(new StageForm { ChampionshipId = championshipId, ChampionshipName = championship.Name });
    }

    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Create(StageForm form)
    {
        if (!TryReadInput(form, out var input))
            return View(form);

        var result = await stages.CreateAsync(CurrentUserId!, form.ChampionshipId, input);
        if (ErrorResult(result) is { } error)
            return error;
        if (!result.Succeeded)
        {
            AddErrors(result);
            return View(form);
        }

        Flash("Stage added.");
        return RedirectToAction("Details", "Championships", new { id = form.ChampionshipId });
    }

    [HttpGet, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(int id)
    {
        var stage = await stages.GetAsync(id);
        if (stage == null)
            return NotFound();
        if (stage.Championship?.OwnerId != CurrentUserId)
            return StatusCode(StatusCodes.Status403Forbidden);

        return View(new StageForm
        {
            Name = stage.Name,
            Track = stage.Track,
            Date = stage.Date.ToString(DateFormat, CultureInfo.InvariantCulture),
            DurationMinutes = stage.DurationMinutes,
            ChampionshipId = stage.ChampionshipId,
            ChampionshipName = stage.Championship!.Name,
        });
    }

    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Edit(int id, StageForm form)
    {
        if (!TryReadInput(form, out var input))
            return View(form);

        var result = await stages.UpdateAsync(CurrentUserId!, id, input);
        if (ErrorResult(result) is { } error)
            return error;
        if (!result.Succeeded)
        {
            AddErrors(result);
            return View(form);
        }

        Flash("Stage saved.");
        return RedirectToAction("Details", "Championships", new { id = form.ChampionshipId });
    }

    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        var stage = await stages.GetAsync(id);
        if (stage == null)
            return NotFound();

        var result = await stages.DeleteAsync(CurrentUserId!, id);
        if (ErrorResult(result) is { } error)
            return error;

        if (result.Succeeded)
            Flash("Stage deleted.");
        else
            FlashError(string.Join(" ", result.Errors.Values));
        return RedirectToAction("Details", "Championships", new { id = stage.ChampionshipId });
    }

    private bool TryReadInput(StageForm form, out StageInput input)
    {
        input = null!;
        var dateOk = DateOnly.TryParseExact(form.Date?.Trim(), DateFormat, CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date);
        if (!string.IsNullOrWhiteSpace(form.Date) && !dateOk)
            ModelState.AddModelError(nameof(form.Date), "Enter a valid date in the format dd.MM.yyyy.");

        if (!ModelState.IsValid)
            return false;

        input = new StageInput(form.Name, form.Track, date, form.DurationMinutes!.Value);
        return true;
    }


    [HttpGet, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Results(int id)
    {
        var stage = await stages.GetAsync(id);
        if (stage == null)
            return NotFound();
        if (stage.Championship?.OwnerId != CurrentUserId)
            return StatusCode(StatusCodes.Status403Forbidden);

        var saved = (await results.GetForStageAsync(id)).ToDictionary(r => r.DriverId);
        var championshipDrivers = await drivers.SearchAsync(stage.ChampionshipId, null, null);

        var defaultStatus = saved.Count == 0 ? "Finished" : "";

        var form = new ResultsForm { StageId = id, StageName = stage.Name };
        foreach (var driver in championshipDrivers)
        {
            var result = saved.GetValueOrDefault(driver.Id);
            form.Rows.Add(new ResultRow
            {
                DriverId = driver.Id,
                DriverName = driver.FullName,
                RaceNumber = driver.RaceNumber,
                Status = result?.Status.ToString() ?? defaultStatus,
                Position = result?.Position,
                DqReason = result?.DqReason,
            });
        }
        return View(form);
    }

    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Results(int id, ResultsForm form)
    {
        var entries = new List<ResultEntry>();
        foreach (var row in form.Rows.Where(r => !string.IsNullOrEmpty(r.Status)))
        {
            if (!Enum.TryParse<ResultStatus>(row.Status, out var status) || !Enum.IsDefined(status))
                return BadRequest();
            entries.Add(new ResultEntry(row.DriverId, status, row.Position, row.DqReason));
        }

        var result = await results.SaveAsync(CurrentUserId!, id, entries);
        if (ErrorResult(result) is { } error)
            return error;
        if (!result.Succeeded)
        {
            AddErrors(result);
            form.StageId = id;
            return View(form);
        }

        Flash("Results saved.");
        return RedirectToAction(nameof(Details), new { id });
    }
}
