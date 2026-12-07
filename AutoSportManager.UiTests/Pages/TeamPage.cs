using OpenQA.Selenium;

namespace AutoSportManager.UiTests.Pages;

public class TeamPage(IWebDriver driver) : BasePage(driver)
{
    public const string Path = "/Team";


    public string TeamName()
    {
        return Text("team-name");
    }
    /// <summary>Clicks the championship link under the team name and opens the championship page.</summary>
    public ChampionshipPage OpenChampionship()
    {
        ClickAndWaitForNewPage("team-championship");
        return new ChampionshipPage(Driver);
    }

    public int DriverRowCount()
    {
        var rows = FindAll("driver-row");
        return rows.Count;
    }
    
}