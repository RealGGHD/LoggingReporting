using Reqnroll;
using System.Diagnostics;

namespace EHU.LoggingReporting.Tests.Core;

[Binding]
public class TestHooks
{
    private readonly ScenarioContext _scenarioContext;
    private readonly Stopwatch _stopwatch = new();
    private AventStack.ExtentReports.ExtentTest? _reportTest;

    public TestHooks(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    [BeforeTestRun]
    public static void BeforeTestRun()
    {
        ReportManager.Initialize();
        LoggerService.Log.Information("Test suite execution started at {Timestamp}", DateTimeOffset.Now);
    }

    [AfterTestRun]
    public static void AfterTestRun()
    {
        LoggerService.Log.Information("Test suite execution finished at {Timestamp}", DateTimeOffset.Now);
        ReportManager.Flush();
        LoggerService.Log.Information("HTML report generated: {ReportPath}", ReportManager.ReportPath);
        LoggerService.Close();
    }

    [BeforeScenario]
    public void Setup()
    {
        var scenarioName = _scenarioContext.ScenarioInfo.Title;
        _reportTest = ReportManager.StartTest(scenarioName);
        _stopwatch.Start();

        LoggerService.Log.Information("Scenario started: {ScenarioName}", scenarioName);
        _reportTest.Info($"Started at {DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz}");
        DriverManager.GetDriver();
    }

    [AfterScenario]
    public void Cleanup()
    {
        _stopwatch.Stop();

        var scenarioName = _scenarioContext.ScenarioInfo.Title;
        var duration = _stopwatch.Elapsed;
        var executionStatus = GetScenarioExecutionStatus();

        if (_scenarioContext.TestError != null)
        {
            LoggerService.Log.Error(_scenarioContext.TestError, "Scenario failed: {ScenarioName}. Duration: {Duration}", scenarioName, duration);
            _reportTest?.Fail(_scenarioContext.TestError);
        }
        else if (executionStatus.Contains("Skip", StringComparison.OrdinalIgnoreCase) ||
                 executionStatus.Contains("Pending", StringComparison.OrdinalIgnoreCase))
        {
            LoggerService.Log.Warning("Scenario skipped: {ScenarioName}. Status: {Status}. Duration: {Duration}", scenarioName, executionStatus, duration);
            _reportTest?.Skip($"Status: {executionStatus}");
        }
        else
        {
            LoggerService.Log.Information("Scenario passed: {ScenarioName}. Duration: {Duration}", scenarioName, duration);
            _reportTest?.Pass("Scenario passed");
        }

        _reportTest?.Info($"Execution time: {duration}");
        DriverManager.QuitDriver();
    }

    private string GetScenarioExecutionStatus()
    {
        var statusProperty = _scenarioContext.GetType().GetProperty("ScenarioExecutionStatus");
        return statusProperty?.GetValue(_scenarioContext)?.ToString() ?? "Passed";
    }
}
