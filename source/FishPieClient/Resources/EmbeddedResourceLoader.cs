using System.Reflection;
using System.Text;
using FishPieClient.Utils;

namespace FishPieClient.Resources;

public sealed class EmbeddedResourceLoader : IResourceLoader
{
    
    private readonly Dictionary<string, byte[]> _embeddedResources = new();
    private readonly Assembly _assembly;
    
    public EmbeddedResourceLoader()
    {
        _assembly = Assembly.GetExecutingAssembly();
        
        Load("Shaders/imgui.vert.glsl");
        Load("Shaders/imgui.frag.glsl");
        
        Load("Shaders/simple.vert.glsl");
        Load("Shaders/simple.frag.glsl");
        
        Load("Textures/natural_bricks/albedo.jpg");
        Load("Textures/natural_bricks/normal.jpg");
        Load("Textures/natural_bricks/specular.jpg");
        
        Load("Textures/sanded_metal/albedo.jpg");
        Load("Textures/sanded_metal/normal.jpg");
        Load("Textures/sanded_metal/specular.jpg");
    }

    private void Load(string resourceName)
    {
        using var stream =
            _assembly.GetManifestResourceStream("FishPieClient.Assets." + resourceName.Replace('/', '.'));
        if (stream == null)
        {
            throw new FileLoadException("Failed to load embedded resource: " + resourceName);
        }

        using var reader = new BinaryReader(stream);
        _embeddedResources[resourceName] = reader.ReadBytes((int)stream.Length);
    }
    
    public string LoadString(string resourceName)
    {
        Errors.Expect(_embeddedResources.ContainsKey(resourceName),
            $"Embedded resource {resourceName} does not exist!");
        return Encoding.UTF8.GetString(_embeddedResources[resourceName]);
    }

    public byte[] LoadBytes(string resourceName)
    {
        Errors.Expect(_embeddedResources.ContainsKey(resourceName),
            $"Embedded resource {resourceName} does not exist!");
        return _embeddedResources[resourceName];
    }
    
    public void Dispose() { }
    
}