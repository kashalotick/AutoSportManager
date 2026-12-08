using OpenQA.Selenium;

namespace AutoSportManager.UiTests.Pages;

public class StageFormPage(IWebDriver driver) : BasePage(driver)
{
    public const string CreatePath = "/Stages/Create";

    public void Submit(string name, string track, string date, string durationMinutes)
    {
        Type("name", name);
        Type("track", track);
        Type("date", date);
        Type("duration", durationMinutes);
        ClickAndWaitForNewPage("submit");
    }
}
