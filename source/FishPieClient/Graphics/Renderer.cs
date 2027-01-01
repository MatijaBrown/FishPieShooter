using System.Numerics;
using System.Runtime.InteropServices;
using FishPieClient.Core;
using FishPieClient.Graphics.Buffers;
using FishPieClient.Graphics.Commands;
using FishPieClient.Graphics.Data;
using FishPieClient.Graphics.Lighting;
using FishPieClient.Graphics.Shaders;
using FishPieClient.Resources;
using Silk.NET.OpenGL;
using Silk.NET.OpenGL.Extensions.ARB;
using Shader = FishPieClient.Graphics.Shaders.Shader;

namespace FishPieClient.Graphics;

public sealed class Renderer : IDisposable
{

    private static ShaderProgram CreateProgram(GL gl, IResourceLoader resourceLoader)
    {
        var sampleVert = new Shader(resourceLoader.LoadString("Shaders/simple.vert.glsl"),
            Shader.Type.Vertex, "simple_vertex_shader", gl);
        var sampleFrag = new Shader(resourceLoader.LoadString("Shaders/simple.frag.glsl"),
            Shader.Type.Fragment, "simple_fragment_shader", gl);

        var prog = new ShaderProgram(sampleVert, sampleFrag, "sample_prog", gl);

        sampleVert.Dispose();
        sampleFrag.Dispose();

        return prog;
    }

    private readonly CommandBuffer _commandBuffer;
    
    private readonly MultiBuffer<PersistentBuffer<CameraData>, CameraData> _cameraBuffer;
    private readonly MultiBuffer<PersistentBuffer<LightData>, LightData> _lightBuffer;
    
    private readonly uint _dummyVao;
    private readonly ShaderProgram _program;
    
    private readonly GL _gl;
    private readonly ArbBindlessTexture _arbBindless;
    
    private MultiBuffer<PersistentBuffer<ObjectData>, ObjectData> _objectDataBuffer;

    public Renderer(GlApi api, IResourceLoader resourceLoader)
    {
        _gl = api.Gl;
        _arbBindless = api.ArbBindless;

        _commandBuffer = new CommandBuffer(_gl);
        
        _cameraBuffer = PersistentBuffer<CameraData>.CreateMultiBuffer(1, "camera_buffer", _gl);
        _lightBuffer = PersistentBuffer<LightData>.CreateMultiBuffer(1, "light_buffer", _gl);
        
        _objectDataBuffer = PersistentBuffer<ObjectData>.CreateMultiBuffer(1, "object_data_buffer", _gl);
        
        _program = CreateProgram(_gl, resourceLoader);
        
        _dummyVao = _gl.GenVertexArray();
        _gl.BindVertexArray(_dummyVao);

        _program.Use();
    }

    public unsafe void Render(Scene scene)
    {
        Span<CameraData> cameraDataView = [scene.Camera.Data];
        _cameraBuffer.Write(cameraDataView, 0);
        
        var (vertexBufferHandle, indexBufferHandle) = scene.MeshManager.Handle;
        _gl.BindBufferBase(BufferTargetARB.ShaderStorageBuffer, 0, vertexBufferHandle);
        _gl.BindBufferRange(BufferTargetARB.ShaderStorageBuffer, 1, _cameraBuffer.Handle,
            _cameraBuffer.FrameOffsetBytes, (uint)sizeof(CameraData));
        _gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, indexBufferHandle);
        
        var commandCount = _commandBuffer.Build(scene);
        _gl.BindBuffer(BufferTargetARB.DrawIndirectBuffer, _commandBuffer.Handle);

        var objectData = scene.Entities.ConvertAll(e =>
        {
            var index = scene.MaterialManager.Index(e.MaterialKey);
            
            return new ObjectData(
                model: (Matrix4x4)e.Transform,
                materialIdIndex: index
            );
        });
        _objectDataBuffer = Utils.ResizeGpuBuffer(objectData, _objectDataBuffer, _gl);
        _objectDataBuffer.Write(CollectionsMarshal.AsSpan(objectData), 0);
        _gl.BindBufferBase(BufferTargetARB.ShaderStorageBuffer, 2, _objectDataBuffer.Handle);

        scene.MaterialManager.Sync();
        _gl.BindBufferBase(BufferTargetARB.ShaderStorageBuffer, 3, scene.MaterialManager.Handle);

        Span<LightData> lightDataView = [scene.Lights];
        _lightBuffer.Write(lightDataView, 0);
        _gl.BindBufferBase(BufferTargetARB.ShaderStorageBuffer, 4, _lightBuffer.Handle);
        
        _arbBindless.ProgramUniformHandle(_program.Handle, 0, scene.TheOneTexture.Handle);
        _arbBindless.ProgramUniformHandle(_program.Handle, 1, scene.TheOneNormal.Handle);
        _arbBindless.ProgramUniformHandle(_program.Handle, 2, scene.TheOneSpecular.Handle);
        
        _gl.MultiDrawElementsIndirect(
            PrimitiveType.Triangles,
            DrawElementsType.UnsignedInt,
            (void*)_commandBuffer.OffsetBytes,
            commandCount,
            0
        );
        
        _lightBuffer.Advance();
        _commandBuffer.Advance();
        _cameraBuffer.Advance();
        _objectDataBuffer.Advance();
        scene.MaterialManager.Advance();
    }

    public void Dispose()
    {
        _gl.DeleteVertexArray(_dummyVao);
        _program.Dispose();
        _lightBuffer.Dispose();
        _commandBuffer.Dispose();
        _cameraBuffer.Dispose();
        _objectDataBuffer.Dispose();
    }
}