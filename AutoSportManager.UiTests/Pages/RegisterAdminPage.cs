using OpenQA.Selenium;

namespace AutoSportManager.UiTests.Pages;

public class RegisterAdminPage(IWebDriver driver) : BasePage(driver)
{
    public const string Path = "/Account/RegisterAdmin";

    public void RegisterAdmin(string login, string password)
    {
        Type("login", login);
        Type("password", password);
        ClickAndWaitForNewPage("submit");
    }
}
