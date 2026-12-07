using OpenQA.Selenium;

namespace AutoSportManager.UiTests.Pages;

public class LoginPage(IWebDriver driver) : BasePage(driver)
{
    public const string Path = "/Account/Login";

    public void LogIn(string login, string password)
    {
        Type("login", login);
        Type("password", password);
        // wait for the next page: the admin panel / team profile, or this page again with an error
        ClickAndWaitForNewPage("submit");
    }

    public string FormErrors => Text("form-errors");
}
