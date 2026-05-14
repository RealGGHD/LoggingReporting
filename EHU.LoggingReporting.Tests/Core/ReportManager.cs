using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace EHU.LoggingReporting.Tests.Core;

public static class ReportManager
{
    private static readonly object Sync = new();
    private static ExtentReports? _extent;
    private static string? _reportPath;

    public static string ReportPath => _reportPath ?? string.Empty;

    public static void Initialize()
    {
        lock (Sync)
        {
            if (_extent != null)
            {
                return;
            }

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var reportDirectory = Path.Combine(ArtifactPaths.TestResultsDirectory, "Reports");
            Directory.CreateDirectory(reportDirectory);

            _reportPath = Path.Combine(reportDirectory, $"EHU_Test_Report_{timestamp}.html");
            var sparkReporter = new ExtentSparkReporter(_reportPath);

            _extent = new ExtentReports();
            _extent.AttachReporter(sparkReporter);
            _extent.AddSystemInfo("Suite timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz"));
            _extent.AddSystemInfo("OS", Environment.OSVersion.ToString());
            _extent.AddSystemInfo(".NET", Environment.Version.ToString());
            _extent.AddSystemInfo("Machine", Environment.MachineName);
        }
    }

    public static ExtentTest StartTest(string testName)
    {
        Initialize();

        lock (Sync)
        {
            return _extent!.CreateTest(testName);
        }
    }

    public static void Flush()
    {
        lock (Sync)
        {
            _extent?.Flush();
        }
    }
}

