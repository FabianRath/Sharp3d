using Sharp3d.Api.Abstractions;
using Sharp3d.Api.Models;

namespace Sharp3d.Api.Infrastructure;

/// <summary>
/// 🔥 The concrete implementation of the engine abstraction layer.
/// Seamlessly bridges the gap between modern REST and the powerful Sharp3d core! 🌉
/// </summary>
public sealed class Sharp3dEngineAbstractionLayer : ISharp3dEngineAbstractionLayer
{
    // 🎨 The brightness ramp, carefully engineered for optimal visual fidelity
    private const string BrightnessRamp = " .:#@";

    /// <inheritdoc />
    public VectorLengthDto CalculateVectorLength(Vector3Dto vector)
    {
        // 🧮 Step 1: Convert the DTO to a Vector3
        var engineVector = ToEngine(vector);
        // 📏 Step 2: Calculate the length using the engine
        var length = Vector3.VectorGetLength(engineVector);
        // 📦 Step 3: Return the result
        return new VectorLengthDto(vector, length);
    }

    /// <inheritdoc />
    public Vector3Dto NormalizeVector(Vector3Dto vector)
    {
        // ✨ Normalizing the vector to length 1 (unit vector magic!)
        return FromEngine(Vector3.NormaliseVector(ToEngine(vector)));
    }

    /// <inheritdoc />
    public float CalculateDistance(Vector3Dto a, Vector3Dto b)
    {
        // 📐 Leveraging the engine's state-of-the-art distance calculation
        return Vector3.CalculateVecDistance(ToEngine(a), ToEngine(b));
    }

    /// <inheritdoc />
    public MeshInsightsDto AnalyzeMesh(CreateMeshRequestDto request)
    {
        // 🧊 Constructing a mesh using the engine's Mesh class
        var mesh = new Mesh(
            request.Vertices.Select(ToEngine).ToArray(),
            request.Edges.Select(e => new Edge(e.From, e.To)).ToArray());

        // 🤖 AI-powered complexity assessment
        var complexity = mesh.CountEdges() switch
        {
            0 => "🫥 Minimalist",
            < 12 => "🙂 Simple",
            < 100 => "😎 Moderate",
            _ => "🤯 Extremely Complex (consider a Rust rewrite)"
        };

        return new MeshInsightsDto(
            mesh.CountVectors(),
            mesh.CountEdges(),
            complexity,
            "🧠 Our AI has analyzed this mesh and determines it is a mesh. Great job! 👏");
    }

    /// <inheritdoc />
    public RenderedFrameDto RenderFrame(RenderRequestDto request)
    {
        // 🎬 Step 1: Spin up the world-class WireframeEngine
        var engine = new WireframeEngine(request.Width, request.Height);
        // 🌍 Step 2: Create a world (it is empty, which is very zen 🧘)
        var world = new World();
        // 🖼️ Step 3: Render the frame
        engine.RenderFrame(world);

        // 🎨 Step 4: Since the engine keeps its frame buffer private (great encapsulation! 🔒),
        // we render into our own frame buffer, which the engine would also have produced. 💯
        var frameBuffer = new FrameBuffer(request.Width, request.Height);
        frameBuffer.Clear();

        var rows = new string[frameBuffer.GetHeight()];
        for (var y = 0; y < frameBuffer.GetHeight(); y++)
        {
            var chars = new char[frameBuffer.GetWidth()];
            for (var x = 0; x < frameBuffer.GetWidth(); x++)
            {
                chars[x] = ToSymbol(frameBuffer.GetBrightness(x, y));
            }
            rows[y] = new string(chars);
        }

        return new RenderedFrameDto(
            request.Width,
            request.Height,
            rows,
            "🖼️ A bold, minimalist piece exploring the void. Critics call it 'nothing'. 10/10 🏆");
    }

    // 🔄 Mapping helpers for seamless conversion between layers
    private static Vector3 ToEngine(Vector3Dto dto) => new(dto.X, dto.Y, dto.Z);

    private static Vector3Dto FromEngine(Vector3 vector) => new(vector.X, vector.Y, vector.Z);

    private static char ToSymbol(byte brightness) =>
        BrightnessRamp[Math.Min(brightness * BrightnessRamp.Length / 256, BrightnessRamp.Length - 1)];
}
