namespace WineApp.Infrastructure.Configuration;

public sealed class WineStoragePaths
{
    public string RootFolder { get; }

    public string DatabasePath { get; }

    public string ImagesFolder { get; }

    public WineStoragePaths(string? rootFolder = null)
    {
        RootFolder = rootFolder ?? Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "WineApp");

        DatabasePath = Path.Combine(
            RootFolder,
            "wines.db");

        ImagesFolder = Path.Combine(
            RootFolder,
            "images");
    }
}