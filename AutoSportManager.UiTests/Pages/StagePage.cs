using OpenQA.Selenium;

namespace AutoSportManager.UiTests.Pages;

public record StageResult(string Position, string DriverName, string Status, int Points, string DqReason);

public class StagePage(IWebDriver driver) : BasePage(driver)
{
    public bool CanEnterResults => Exists("enter-results");

    public List<StageResult> Results => FindAll("result-row")
        .Select(row => new StageResult(
            TextIn(row, "position"),
            TextIn(row, "driver-name"),
            TextIn(row, "status"),
            int.Parse(TextIn(row, "points")),
            TextIn(row, "dq-reason")))
        .ToList();

    public StandingsPage OpenChampionshipStandings()
    {
        ClickAndWaitForNewPage("stage-championship");
        return new ChampionshipPage(Driver).OpenStandings();
    }

    public ResultsFormPage EnterResults()
    {
        ClickAndWaitForNewPage("enter-results");
        return new ResultsFormPage(Driver);
    }
}
