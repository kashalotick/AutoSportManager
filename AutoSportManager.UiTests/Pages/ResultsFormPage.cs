using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutoSportManager.UiTests.Pages;


public class ResultsFormPage(IWebDriver driver) : BasePage(driver)
{
    public const string NoResult = "Did not take part";

    public void SetResult(string driverName, string status, int? position = null, string? dqReason = null)
    {
        var row = Row(driverName);
        new SelectElement(FindIn(row, "status")).SelectByText(status);

        if (position != null)
        {
            var input = FindIn(row, "position");
            input.Clear();
            input.SendKeys(position.ToString());
        }
        if (dqReason != null)
        {
            var input = FindIn(row, "dq-reason");
            input.Clear();
            input.SendKeys(dqReason);
        }
    }

    public void ClearAll()
    {
        foreach (var row in FindAll("result-row"))
            new SelectElement(FindIn(row, "status")).SelectByText(NoResult);
    }

    public void Save() => ClickAndWaitForNewPage("submit");

    public string FormErrors => Text("form-errors");

    private IWebElement Row(string driverName) =>
        FindAll("result-row").FirstOrDefault(row => TextIn(row, "driver-name") == driverName)
        ?? throw new NoSuchElementException($"No results row for '{driverName}'.");
}
