using System.Numerics;
using System.Runtime.InteropServices;

namespace FishPieClient.Graphics;

[StructLayout(LayoutKind.Sequential)]
public struct VertexData
{
    
    public Vector3 Position;
    public Vector3 Tangent;
    public Vector3 Normal;
    public Vector3 Bitangent;
    public Vector2 Uv;
    
    public VertexData(Vector3 position, Vector3 tangent, Vector3 normal, Vector3 bitangent, Vector2 uv)
    {
        Position = position;
        Tangent = tangent;
        Normal = normal;
        Bitangent = bitangent;
        Uv = uv;
    }

    public VertexData(float x, float y, float z, float tangentX, float tangentY, float tangentZ,
        float normalX, float normalY, float normalZ, float bitangentX, float bitangentY, float bitangentZ, float u, float v)
    {
        Position = new Vector3(x, y, z);
        Tangent = new Vector3(tangentX, tangentY, tangentZ);
        Normal = new Vector3(normalX, normalY, normalZ);
        Bitangent = new Vector3(bitangentX, bitangentY, bitangentZ);
        Uv = new Vector2(u, v);
    }
    
}