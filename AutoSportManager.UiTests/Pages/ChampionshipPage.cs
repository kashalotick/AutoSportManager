using OpenQA.Selenium;

namespace AutoSportManager.UiTests.Pages;

/// <summary>Championships/Details: name, calendar of stages, teams.</summary>
public class ChampionshipPage(IWebDriver driver) : BasePage(driver)
{
    public string Name => Text("championship-name");

    /// <summary>
    /// Names of all teams in the "Teams" list. Each team is a team-row with a team-link inside,
    /// so we take every team-link on the page and read its text.
    /// </summary>
    public List<string> TeamNames => FindAll("team-link").Select(link => link.Text).ToList();
}
