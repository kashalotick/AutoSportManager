using OpenQA.Selenium;

namespace AutoSportManager.UiTests.Pages;

public class ChampionshipPage(IWebDriver driver) : BasePage(driver)
{

    public string Name => Text("championship-name");

    public List<string> TeamNames => FindAll("team-link").Select(link => link.Text).ToList();

    public List<string> StageNames => FindAll("stage-link").Select(link => link.Text).ToList();

    public bool HasOwnerButtons => Exists("add-stage") || Exists("edit-stage") || Exists("delete-stage");

    public StageFormPage AddStage()
    {
        ClickAndWaitForNewPage("add-stage");
        return new StageFormPage(Driver);
    }

    public StagePage OpenStage(string name)
    {
        ClickAndWaitForNewPage(FindByText("stage-link", name));
        return new StagePage(Driver);
    }

    public DriversPage OpenDrivers()
    {
        ClickAndWaitForNewPage("nav-drivers");
        return new DriversPage(Driver);
    }

    public StandingsPage OpenStandings()
    {
        ClickAndWaitForNewPage("nav-standings");
        return new StandingsPage(Driver);
    }
}
