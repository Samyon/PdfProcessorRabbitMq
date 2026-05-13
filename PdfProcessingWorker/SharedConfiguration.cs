namespace PdfProcessingWorker;

public static class SharedConfiguration
{
    public static void AddSharedConfiguration(
        this ConfigurationManager configuration,
        string contentRoot,
        string environment)
    {
        var sharedConfig = Path.GetFullPath(Path.Combine(
            contentRoot,
            "..",
            "SharedLib",
            "Config",
            "appsettings.shared.json"));

        configuration.Sources.Clear();

        configuration
            .AddJsonFile(sharedConfig, optional: true)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile(
                $"appsettings.{environment}.json",
                optional: true)
            .AddEnvironmentVariables();
    }
}
