using OpenQA.Selenium;

namespace AutoSportManager.UiTests.Pages;

public class LoginPage(IWebDriver driver) : BasePage(driver)
{
    public const string Path = "/Account/Login";

    public void LogIn(string login, string password)
    {
        Type("login", login);
        Type("password", password);
        ClickAndWaitForNewPage("submit");
    }

    public string FormErrors => Text("form-errors");
}
