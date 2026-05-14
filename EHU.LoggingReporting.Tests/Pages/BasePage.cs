using EHU.LoggingReporting.Tests.Core;
using OpenQA.Selenium;

namespace EHU.LoggingReporting.Tests.Pages;

public class BasePage
{
    protected readonly IWebDriver driver;

    public BasePage()
    {
        driver = DriverManager.GetDriver();
    }

    protected void NavigateTo(string url)
    {
        LoggerService.Log.Debug("Navigating to {Url}", url);
        driver.Navigate().GoToUrl(url);
    }

    protected string GetUrl()
    {
        return driver.Url;
    }

    protected string GetPageSource()
    {
        return driver.PageSource;
    }
}
