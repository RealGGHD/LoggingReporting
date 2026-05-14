using Serilog;
using Serilog.Events;

namespace EHU.LoggingReporting.Tests.Core;

public static class LoggerService
{
    private static readonly Lazy<ILogger> LoggerInstance = new(CreateLogger);

    public static ILogger Log => LoggerInstance.Value;

    private static ILogger CreateLogger()
    {
        var logDirectory = Path.Combine(ArtifactPaths.TestResultsDirectory, "Logs");
        Directory.CreateDirectory(logDirectory);

        return new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.WithProperty("Application", "EHU Logging Reporting Tests")
            .WriteTo.Console(LogEventLevel.Information)
            .WriteTo.File(
                Path.Combine(logDirectory, "test-run-.log"),
                rollingInterval: RollingInterval.Day,
                restrictedToMinimumLevel: LogEventLevel.Debug,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();
    }

    public static void Close()
    {
        if (LoggerInstance.IsValueCreated)
        {
            Log.Information("Closing logger");
            (Log as IDisposable)?.Dispose();
        }
    }
}

