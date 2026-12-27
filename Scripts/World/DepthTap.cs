using Godot;

namespace CampCheck.World;

/// <summary>
/// Copies how far away everything on screen is into a picture that a shader over the finished frame can read. Godot offers that
/// only to shaders inside the 3D scene. All of this runs on the thread that draws.
/// </summary>
internal sealed partial class DepthTap : CompositorEffect
{
    private const string Code = """
        #version 450
        layout(local_size_x = 8, local_size_y = 8, local_size_z = 1) in;
        layout(set = 0, binding = 0) uniform sampler2D from;
        layout(r32f, set = 0, binding = 1) uniform restrict writeonly image2D to;
        void main() {
            ivec2 at = ivec2(gl_GlobalInvocationID.xy);
            if (any(greaterThanEqual(at, imageSize(to)))) return;
            imageStore(to, at, vec4(texelFetch(from, at, 0).r));
        }
        """;

    /// <summary>The nearer, the larger, as Godot keeps it.</summary>
    internal Texture2Drd Picture { get; } = new();
    internal bool Works { get; private set; }

    private RenderingDevice? _device;
    private Rid _shader, _pipeline, _sampler, _copy;
    private Vector2I _size;
    private bool _failed;

    public DepthTap() => EffectCallbackType = EffectCallbackTypeEnum.PostTransparent;

    public override void _RenderCallback(int effectCallbackType, RenderData renderData)
    {
        if (_failed) return;
        try
        {
            if (renderData.GetRenderSceneBuffers() is not RenderSceneBuffersRD buffers) return;
            var size = buffers.GetInternalSize();
            if (size.X <= 0 || size.Y <= 0) return;
            _device ??= RenderingServer.GetRenderingDevice();
            if (!_pipeline.IsValid)
            {
                using var source = new RDShaderSource { SourceCompute = Code };
                var compiled = _device.ShaderCompileSpirVFromSource(source);
                if (compiled.CompileErrorCompute != "") throw new InvalidOperationException(compiled.CompileErrorCompute);
                _shader = _device.ShaderCreateFromSpirV(compiled);
                _pipeline = _device.ComputePipelineCreate(_shader);
                _sampler = _device.SamplerCreate(new RDSamplerState());
            }
            if (size != _size)
            {
                var old = _copy;
                _copy = _device.TextureCreate(new RDTextureFormat
                {
                    Width = (uint)size.X, Height = (uint)size.Y, Format = RenderingDevice.DataFormat.R32Sfloat,
                    UsageBits = RenderingDevice.TextureUsageBits.StorageBit | RenderingDevice.TextureUsageBits.SamplingBit,
                }, new RDTextureView());
                Picture.TextureRdRid = _copy;
                if (old.IsValid) _device.FreeRid(old);
                _size = size;
            }
            var from = new RDUniform { UniformType = RenderingDevice.UniformType.SamplerWithTexture, Binding = 0 };
            from.AddId(_sampler);
            from.AddId(buffers.GetDepthLayer(0));
            var to = new RDUniform { UniformType = RenderingDevice.UniformType.Image, Binding = 1 };
            to.AddId(_copy);
            var set = UniformSetCacheRD.GetCache(_shader, 0, [from, to]);
            long list = _device.ComputeListBegin();
            _device.ComputeListBindComputePipeline(list, _pipeline);
            _device.ComputeListBindUniformSet(list, set, 0);
            _device.ComputeListDispatch(list, (uint)(size.X + 7) / 8, (uint)(size.Y + 7) / 8, 1);
            _device.ComputeListEnd();
            Works = true;
        }
        catch (Exception ex)
        {
            // The wormhole then covers what stands in front of it.
            _failed = true;
            Works = false;
            GD.PushWarning("EverQuest: the wormhole cannot see what is in front of it: " + ex.Message);
        }
    }

    internal void Release()
    {
        Works = false;
        _failed = true;
        Picture.TextureRdRid = default;
        var (device, rids) = (_device, new[] { _copy, _pipeline, _shader, _sampler });
        if (device == null) return;
        RenderingServer.CallOnRenderThread(Callable.From(() => { foreach (var rid in rids) if (rid.IsValid) device.FreeRid(rid); }));
        _device = null;
    }
}
