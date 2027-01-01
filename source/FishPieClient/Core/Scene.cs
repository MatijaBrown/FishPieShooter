using System.Numerics;
using FishPieClient.Graphics;
using FishPieClient.Graphics.Lighting;
using FishPieClient.Graphics.Materials;
using FishPieClient.Graphics.Mesh;
using FishPieClient.Graphics.Textures;
using FishPieClient.Maths;

namespace FishPieClient.Core;

public sealed class Scene : IDisposable
{

    public LightData Lights;
    
    public List<Entity> Entities { get; } = [];
    
    public MeshManager MeshManager { get; }
    
    public MaterialManager MaterialManager { get; }
    
    public Camera Camera { get; }
    
    public Texture TheOneTexture { get; }
    
    public Texture TheOneNormal { get; }
    
    public Scene(MeshManager meshManager, MaterialManager materialManager, Camera camera, Texture theOneTexture, Texture theOneNormal)
    {
        MeshManager = meshManager;
        MaterialManager = materialManager;
        Camera = camera;
        TheOneTexture = theOneTexture;
        TheOneNormal = theOneNormal;
        Lights = new LightData()
        {
            Ambient = new Colour(0.5f, 0.5f, 0.5f),
            Light = new PointLight(
                Position: Vector3.Zero,
                Colour: Colour.White,
                ConstantAttenuation: 1.0f,
                LinearAttenuation: 0.007f,
                QuadraticAttenuation: 0.0002f
            )
        };
    }

    public IntersectionResult? IntersectRay(Ray ray)
    {
        IntersectionResult? result = null;
        float minDistance = float.PositiveInfinity;
        
        foreach (var entity in Entities)
        {
            Matrix4x4.Invert((Matrix4x4)entity.Transform, out var invTransform);
            var transformedRay = new Ray(
                Vector3.Transform(ray.Origin, invTransform),
                Vector3.TransformNormal(ray.Direction, invTransform)
            );

            var indices = MeshManager.IndexData(entity.MeshView);
            var vertices = MeshManager.VertexData(entity.MeshView);
            
            for (int i = 0; i < entity.MeshView.IndexCount; i += 3)
            {
                var v0 = vertices[(int)indices[i + 0]].Position;
                var v1 = vertices[(int)indices[i + 1]].Position;
                var v2 = vertices[(int)indices[i + 2]].Position;

                var distance = Ray.Intersect(transformedRay, v0, v1, v2);
                if (distance.HasValue)
                {
                    var intersectionPoint = transformedRay.Origin + transformedRay.Direction * distance.Value;

                    if (result == null || distance.Value < minDistance)
                    {
                        result = new IntersectionResult(entity, intersectionPoint);
                        minDistance = distance.Value;
                    }
                }
            }
        }

        return result;
    }

    public void Dispose()
    {
        
    }
}