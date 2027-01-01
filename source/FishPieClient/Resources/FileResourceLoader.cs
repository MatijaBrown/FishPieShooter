using Serilog;

namespace FishPieClient.Resources;

public sealed class FileResourceLoader(string root) : IResourceLoader
{

    public string LoadString(string resourceName)
    {
        Log.Information("Loading string from file {resourceName}.", resourceName);
        return File.ReadAllText(Path.Combine(root, resourceName));
    }

    public byte[] LoadBytes(string resourceName)
    {
        Log.Information("Loading data from file {resourceName}", resourceName);
        return File.ReadAllBytes(Path.Combine(root, resourceName));
    }
    
    public void Dispose() { }
    
}