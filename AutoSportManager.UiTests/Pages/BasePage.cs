using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace AutoSportManager.UiTests.Pages;


public abstract class BasePage(IWebDriver driver)
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    protected IWebDriver Driver { get; } = driver;

    public static By TestId(string id) => By.CssSelector($"[data-testid='{id}']");

    protected IWebElement Find(string testId) =>
        new WebDriverWait(Driver, Timeout).Until(d => d.FindElement(TestId(testId)));

    protected IReadOnlyCollection<IWebElement> FindAll(string testId) => Driver.FindElements(TestId(testId));

    protected bool Exists(string testId) => FindAll(testId).Count > 0;

    protected void Click(string testId) => Find(testId).Click();

    protected void Type(string testId, string text)
    {
        var input = Find(testId);
        input.Clear();
        input.SendKeys(text);
    }

    protected void Choose(string testId, string optionText) =>
        new SelectElement(Find(testId)).SelectByText(optionText);

    protected string Text(string testId) => Find(testId).Text;
    
    protected void ClickAndWaitForNewPage(string testId) => ClickAndWaitForNewPage(Find(testId));

    protected void ClickAndWaitForNewPage(IWebElement element)
    {
        element.Click();
        var wait = new WebDriverWait(Driver, Timeout);
        wait.Until(_page =>
        {
            try
            {
                _ = element.Enabled;
                return false; 
            }
            catch (StaleElementReferenceException)
            {
                return true; 
            }
            catch (UnknownErrorException e) when (e.Message.Contains("does not belong to the document"))
            {
                return true;  
            }
        });
        wait.Until(d => ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState")?.ToString() == "complete");
    }


    protected static IWebElement FindIn(IWebElement parent, string testId) => parent.FindElement(TestId(testId));

    protected static string TextIn(IWebElement parent, string testId) => FindIn(parent, testId).Text;

    protected IWebElement FindByText(string testId, string text) =>
        FindAll(testId).FirstOrDefault(e => e.Text == text)
        ?? throw new NoSuchElementException($"No [data-testid='{testId}'] with text '{text}'.");


    public string FieldError(string field) => Text($"error-{field}");

    public string? CurrentUser => Exists("nav-user") ? Text("nav-user") : null;

    public string? FlashMessage => Exists("flash-message") ? Text("flash-message") : null;
    public string? FlashError => Exists("flash-error") ? Text("flash-error") : null;

    public string Url => Driver.Url;
    
    public string CurrentPath => new Uri(Driver.Url).AbsolutePath;

    public void LogOut() => ClickAndWaitForNewPage("logout");
}
