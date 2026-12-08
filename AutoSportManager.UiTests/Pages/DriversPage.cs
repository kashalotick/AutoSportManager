using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutoSportManager.UiTests.Pages;

public class DriversPage(IWebDriver driver) : BasePage(driver)
{
    public List<string> DriverNames => FindAll("driver-name").Select(cell => cell.Text).ToList();

    public bool NothingFound => Exists("nothing-found");



    public void Search(string? query, string? teamName)
    {
        if (query != null)
            Type("search-query", query);
        if (teamName != null)
            new SelectElement(Find("search-team")).SelectByText(teamName);
        ClickAndWaitForNewPage("search-submit");
    }
}
