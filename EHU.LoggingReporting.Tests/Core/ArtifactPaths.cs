namespace EHU.LoggingReporting.Tests.Core;

public static class ArtifactPaths
{
    public static string TestResultsDirectory => Path.Combine(ProjectDirectory, "TestResults");

    private static string ProjectDirectory
    {
        get
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);

            while (directory != null && !File.Exists(Path.Combine(directory.FullName, "EHU.LoggingReporting.Tests.csproj")))
            {
                directory = directory.Parent;
            }

            return directory?.FullName ?? AppContext.BaseDirectory;
        }
    }
}
