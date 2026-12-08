using OpenQA.Selenium;

namespace AutoSportManager.UiTests.Pages;

public class AdminPage(IWebDriver driver) : BasePage(driver)
{
    public const string Path = "/Admin";

    public List<string> ChampionshipNames => FindAll("championship-link").Select(link => link.Text).ToList();

    public ChampionshipPage CreateChampionship(string name)
    {
        ClickAndWaitForNewPage("create-championship");
        Type("name", name);
        ClickAndWaitForNewPage("submit");
        return new ChampionshipPage(Driver);
    }

    public ChampionshipPage OpenChampionship(string name)
    {
        ClickAndWaitForNewPage(FindByText("championship-link", name));
        return new ChampionshipPage(Driver);
    }
}
