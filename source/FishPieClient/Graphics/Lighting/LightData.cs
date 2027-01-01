namespace FishPieClient.Graphics.Lighting;

public struct LightData(Colour ambient, PointLight light)
{

    public Colour Ambient = ambient;
    public PointLight Light = light;
    
}