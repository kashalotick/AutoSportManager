using OpenQA.Selenium;

namespace AutoSportManager.UiTests.Pages;

public class DriverFormPage(IWebDriver driver) : BasePage(driver)
{
    public const string AddPath = "/Team/AddDriver";

    public void Submit(string firstName, string lastName, string country, string raceNumber)
    {
        Type("first-name", firstName);
        Type("last-name", lastName);
        Type("country", country);
        SubmitRaceNumber(raceNumber);
    }

    public void SubmitRaceNumber(string raceNumber)
    {
        Type("race-number", raceNumber);
        ClickAndWaitForNewPage("submit");
    }
}
