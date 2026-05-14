using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace EHU.LoggingReporting.Tests.Core;

public static class DriverManager
{
    private static IWebDriver? _driver;

    public static IWebDriver GetDriver()
    {
        if (_driver == null)
        {
            LoggerService.Log.Debug("Creating Chrome WebDriver instance");

            try
            {
                var options = new ChromeOptions();
                options.AddArgument("--start-maximized");

                _driver = new ChromeDriver(options);
                LoggerService.Log.Information("Chrome WebDriver started");
            }
            catch (Exception ex)
            {
                LoggerService.Log.Fatal(ex, "Chrome WebDriver could not be started");
                throw;
            }
        }

        return _driver;
    }

    public static void QuitDriver()
    {
        try
        {
            LoggerService.Log.Debug("Closing Chrome WebDriver instance");
            _driver?.Quit();
            _driver?.Dispose();
            LoggerService.Log.Information("Chrome WebDriver closed");
        }
        catch (Exception ex)
        {
            LoggerService.Log.Error(ex, "Failed to close Chrome WebDriver cleanly");
        }
        finally
        {
            _driver = null;
        }
    }
}
