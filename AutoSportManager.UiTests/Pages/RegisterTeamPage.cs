using OpenQA.Selenium;

namespace AutoSportManager.UiTests.Pages;

public class RegisterTeamPage(IWebDriver driver) : BasePage(driver)
{
    public const string Path = "/Account/RegisterTeam";

    public void RegisterTeam(string name, string country, string championshipName, string login, string password)
    {
        Type("team-name", name);
        Type("country", country);
        Choose("championship", championshipName);
        Type("login", login);
        Type("password", password);
        ClickAndWaitForNewPage("submit");
    }
}
