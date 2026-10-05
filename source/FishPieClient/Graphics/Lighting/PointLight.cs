using System.Numerics;
using System.Runtime.InteropServices;

namespace FishPieClient.Graphics.Lighting;

[StructLayout(LayoutKind.Sequential)]
public readonly record struct PointLight(
    Vector3 Position,
    Colour Colour,
    
    float ConstantAttenuation,
    float LinearAttenuation,
    float QuadraticAttenuation
);