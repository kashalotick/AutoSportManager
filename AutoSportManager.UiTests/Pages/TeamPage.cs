using OpenQA.Selenium;

namespace AutoSportManager.UiTests.Pages;

public record TeamDriver(int Id, int RaceNumber, string Name);

public class TeamPage(IWebDriver driver) : BasePage(driver)
{
    public const string Path = "/Team";

    public string TeamName() => Text("team-name");

    public ChampionshipPage OpenChampionship()
    {
        ClickAndWaitForNewPage("team-championship");
        return new ChampionshipPage(Driver);
    }
    
    public List<TeamDriver> Drivers => FindAll("driver-row")
        .Select(row => new TeamDriver(
            int.Parse(row.GetAttribute("data-driver-id")!),
            int.Parse(TextIn(row, "driver-number")),
            TextIn(row, "driver-name")))
        .ToList();

    public DriverFormPage AddDriver()
    {
        ClickAndWaitForNewPage("add-driver");
        return new DriverFormPage(Driver);
    }

    public DriverFormPage EditDriver(string driverName)
    {
        ClickAndWaitForNewPage(FindIn(Row(driverName), "edit-driver"));
        return new DriverFormPage(Driver);
    }

    public void DeleteDriver(string driverName) => ClickAndWaitForNewPage(FindIn(Row(driverName), "delete-driver"));

    private IWebElement Row(string driverName) =>
        FindAll("driver-row").FirstOrDefault(row => TextIn(row, "driver-name") == driverName)
        ?? throw new NoSuchElementException($"No driver '{driverName}' in the team.");
}
