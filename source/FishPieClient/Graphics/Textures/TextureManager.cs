using System.Runtime.InteropServices;
using FishPieClient.Graphics.Buffers;
using Silk.NET.OpenGL;

namespace FishPieClient.Graphics.Textures;

public sealed class TextureManager(GL gl) : IDisposable
{
    
    private readonly List<Texture> _textures = [];
    
    private List<ulong> _cpuBuffer = [];
    private Buffer<ulong> _gpuBuffer = new(1, "bindless_textures", gl);

    public uint Handle => _gpuBuffer.Handle;

    public uint Add(params Texture[] textures)
    {
        var newIndex = (uint)_textures.Count;
        
        _textures.AddRange(textures);
        _cpuBuffer = _textures.Select(tex => tex.Handle).ToList();
        
        _gpuBuffer = Utils.ResizeGpuBuffer(_cpuBuffer, _gpuBuffer, gl);
        _gpuBuffer.Write(CollectionsMarshal.AsSpan(_cpuBuffer), 0);

        return newIndex;
    }

    public uint Add(List<Texture> textures)
    {
        var newIndex = (uint)_textures.Count;
        
        _textures.AddRange(textures);
        _cpuBuffer = _textures.Select(tex => tex.Handle).ToList();
        
        _gpuBuffer = Utils.ResizeGpuBuffer(_cpuBuffer, _gpuBuffer, gl);
        _gpuBuffer.Write(CollectionsMarshal.AsSpan(_cpuBuffer), 0);

        return newIndex;
    }
    
    public void Dispose()
    {
        _gpuBuffer.Dispose();
        foreach (var texture in _textures)
        {
            texture.Dispose();
        }
    }
    
}