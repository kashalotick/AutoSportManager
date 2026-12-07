using AutoSportManager.Web.Data;
using AutoSportManager.Web.Data.Entities;
using AutoSportManager.Web.Models;
using AutoSportManager.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AutoSportManager.Web.Controllers;

public class AccountController(
    IAccountService accounts,
    IChampionshipService championships,
    SignInManager<AppUser> signInManager,
    UserManager<AppUser> userManager) : AppController
{

    [HttpGet]
    public async Task<IActionResult> RegisterTeam() =>
        View(new TeamRegistrationForm { Championships = await championships.GetAllAsync() });

    [HttpPost]
    public async Task<IActionResult> RegisterTeam(TeamRegistrationForm form)
    {
        form.Championships = await championships.GetAllAsync();
        if (!ModelState.IsValid)
            return View(form);

        var result = await accounts.RegisterTeamAsync(new TeamRegistration(
            form.TeamName, form.Country, form.ChampionshipId!.Value, form.Login, form.Password));
        if (!result.Succeeded)
        {
            AddErrors(result);
            return View(form);
        }

        Flash("The team is registered. Log in to continue.");
        return RedirectToAction(nameof(Login));
    }


    [HttpGet]
    public IActionResult RegisterAdmin() => View(new AdminRegistrationForm());

    [HttpPost]
    public async Task<IActionResult> RegisterAdmin(AdminRegistrationForm form)
    {
        if (!ModelState.IsValid)
            return View(form);

        var result = await accounts.RegisterAdminAsync(new AdminRegistration(form.Login, form.Password));
        if (!result.Succeeded)
        {
            AddErrors(result);
            return View(form);
        }

        Flash("The administrator is registered. Log in to continue.");
        return RedirectToAction(nameof(Login));
    }


    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginForm());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginForm form, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
            return View(form);

        var signIn = await signInManager.PasswordSignInAsync(form.Login, form.Password, isPersistent: false, lockoutOnFailure: false);
        if (!signIn.Succeeded)
        {
            ModelState.AddModelError("", "Invalid login or password");
            return View(form);
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        var user = await userManager.FindByNameAsync(form.Login);
        return await userManager.IsInRoleAsync(user!, Roles.Admin)
            ? RedirectToAction("Index", "Admin")
            : RedirectToAction("Index", "Team");
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View("Status", StatusCodes.Status403Forbidden);
    }
}
