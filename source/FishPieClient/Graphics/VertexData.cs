using System.Numerics;
using System.Runtime.InteropServices;

namespace FishPieClient.Graphics;

[StructLayout(LayoutKind.Sequential)]
public struct VertexData
{
    
    public Vector3 Position;
    public Vector3 Normal;
    public Vector2 Uv;
    
    public VertexData(Vector3 position, Vector3 normal, Vector2 uv)
    {
        Position = position;
        Normal = normal;
        Uv = uv;
    }

    public VertexData(float x, float y, float z, float normalX, float normalY, float normalZ, float u, float v)
    {
        Position = new Vector3(x, y, z);
        Normal = new Vector3(normalX, normalY, normalZ);
        Uv = new Vector2(u, v);
    }
    
}