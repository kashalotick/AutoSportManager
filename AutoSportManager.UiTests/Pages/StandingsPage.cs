using OpenQA.Selenium;

namespace AutoSportManager.UiTests.Pages;

public record Standing(int Place, string Name, int Points, int Wins);

public class StandingsPage(IWebDriver driver) : BasePage(driver)
{
    public List<Standing> Drivers => Table("driver-standings");
    public List<Standing> Teams => Table("team-standings");

    private List<Standing> Table(string testId) => Find(testId)
        .FindElements(TestId("standing-row"))
        .Select(row => new Standing(
            int.Parse(TextIn(row, "place")),
            TextIn(row, "name"),
            int.Parse(TextIn(row, "points")),
            int.Parse(TextIn(row, "wins"))))
        .ToList();
}
