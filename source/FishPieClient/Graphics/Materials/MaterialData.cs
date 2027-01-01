using System.Runtime.InteropServices;

namespace FishPieClient.Graphics.Materials;

[StructLayout(LayoutKind.Sequential)]
public struct MaterialData(uint albedoTextureIndex, uint normalTextureIndex, uint specularTextureIndex)
{

    public uint AlbedoTextureIndex = albedoTextureIndex;
    public uint NormalTextureIndex = normalTextureIndex;
    public uint SpecularTextureIndex = specularTextureIndex;

}