using System.Security.Claims;
using AutoSportManager.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutoSportManager.Web.Controllers;

public abstract class AppController : Controller
{
    protected string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    protected IActionResult? ErrorResult(ServiceResult result) => result.Status switch
    {
        ServiceStatus.NotFound => NotFound(),
        ServiceStatus.Forbidden => StatusCode(StatusCodes.Status403Forbidden),
        _ => null,
    };

    protected void AddErrors(ServiceResult result)
    {
        foreach (var (field, message) in result.Errors)
            ModelState.AddModelError(field, message);
    }

    protected void Flash(string message) => TempData["Message"] = message;
    protected void FlashError(string message) => TempData["Error"] = message;
}
