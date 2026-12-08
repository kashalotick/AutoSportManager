using System.Drawing;
using AutoSportManager.UiTests.Pages;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace AutoSportManager.UiTests.Infrastructure;

public abstract class UiTestBase : IAsyncLifetime
{
    protected AppHost App { get; private set; } = null!;
    protected IWebDriver Driver { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        App = await AppHost.StartAsync();
        var browser = TestSettings.Browser;
        var options = new ChromeOptions();
        if (browser.Headless)
            options.AddArgument("--headless=new");
        Driver = new ChromeDriver(options);
        Driver.Manage().Window.Size = new Size(browser.Width, browser.Height);
    }

    public async Task DisposeAsync()
    {
        Driver?.Quit();
        if (App != null)
            await App.DisposeAsync();
    }

    protected void Open(string path) => Driver.Navigate().GoToUrl(App.BaseUrl + path);

    protected LoginPage OpenLogin()
    {
        Open(LoginPage.Path);
        return new LoginPage(Driver);
    }

    protected void LogInAs(string login, string password = TestData.Password) =>
        OpenLogin().LogIn(login, password);

    protected ChampionshipPage OpenChampionship(string name)
    {
        Open("/");
        var link = Driver.FindElements(BasePage.TestId("championship-link")).First(l => l.Text == name);
        link.Click();
        return new ChampionshipPage(Driver);
    }
    
}
