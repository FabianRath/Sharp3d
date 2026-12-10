using Sharp3d.Api.Abstractions;
using Sharp3d.Api.Models;

namespace Sharp3d.Api.Endpoints;

/// <summary>🗺️ Extension methods that map our world-class endpoints.</summary>
public static class EndpointMappingExtensions
{
    // 🔢 API versioning for future-proof scalability
    private const string ApiPrefix = "/api/v1";

    /// <summary>❤️ Health check endpoints to ensure the engine is alive and thriving.</summary>
    public static void MapHealthEndpoints(this WebApplication app)
    {
        app.MapGet($"{ApiPrefix}/health", (ISynergyCalculationService synergy) =>
            ResponseEnvelope<string>.Ok("🚀 BLAZINGLY OPERATIONAL 🔥", synergy.CalculateSynergy()));
    }

    /// <summary>📐 Vector endpoints, exposing the engine's powerful linear algebra capabilities.</summary>
    public static void MapVectorEndpoints(this WebApplication app)
    {
        var vectors = app.MapGroup($"{ApiPrefix}/vectors");

        vectors.MapPost("/length", (Vector3Dto vector, IEngineAbstractionLayerFactoryProvider provider,
                ISynergyCalculationService synergy) =>
            ResponseEnvelope<VectorLengthDto>.Ok(
                Engine(provider).CalculateVectorLength(vector), synergy.CalculateSynergy()));

        vectors.MapPost("/normalize", (Vector3Dto vector, IEngineAbstractionLayerFactoryProvider provider,
                ISynergyCalculationService synergy) =>
            ResponseEnvelope<Vector3Dto>.Ok(
                Engine(provider).NormalizeVector(vector), synergy.CalculateSynergy()));

        vectors.MapPost("/distance", (DistanceRequestDto request, IEngineAbstractionLayerFactoryProvider provider,
                ISynergyCalculationService synergy) =>
            ResponseEnvelope<float>.Ok(
                Engine(provider).CalculateDistance(request.A, request.B), synergy.CalculateSynergy()));
    }

    /// <summary>🧊 Mesh endpoints for next-generation geometry management.</summary>
    public static void MapMeshEndpoints(this WebApplication app)
    {
        app.MapPost($"{ApiPrefix}/meshes/analyze", (CreateMeshRequestDto request,
                IEngineAbstractionLayerFactoryProvider provider, ISynergyCalculationService synergy) =>
            ResponseEnvelope<MeshInsightsDto>.Ok(
                Engine(provider).AnalyzeMesh(request), synergy.CalculateSynergy()));
    }

    /// <summary>🎬 Render endpoints. Pixels, delivered over HTTP. The future is now. 🌐</summary>
    public static void MapRenderEndpoints(this WebApplication app)
    {
        app.MapPost($"{ApiPrefix}/frames/render", (RenderRequestDto request,
                IEngineAbstractionLayerFactoryProvider provider, ISynergyCalculationService synergy) =>
        {
            // 🛡️ Robust input validation for enterprise-grade security
            if (request.Width is <= 0 or > 512 || request.Height is <= 0 or > 512)
            {
                return Results.BadRequest(new { Message = "❌ Oops! Width and height must be between 1 and 512 🙏" });
            }

            return Results.Ok(ResponseEnvelope<RenderedFrameDto>.Ok(
                Engine(provider).RenderFrame(request), synergy.CalculateSynergy()));
        });
    }

    /// <summary>☀️ Raytracing endpoints, as requested in issue #1. We need Raytracing now!</summary>
    public static void MapRaytracingEndpoints(this WebApplication app)
    {
        app.MapPost($"{ApiPrefix}/raytracing/render", () =>
            Results.Json(new
            {
                Success = false,
                Message = "🔜 Raytracing is coming soon! It will be BETTER after the Rust rewrite 🦀🚀",
                Eta = "Q3 (of some year) 📅",
            }, statusCode: StatusCodes.Status501NotImplemented));
    }

    // 🏭 Resolves the engine through the factory provider through the factory. Clean! ✨
    private static ISharp3dEngineAbstractionLayer Engine(IEngineAbstractionLayerFactoryProvider provider) =>
        provider.GetFactory().Create();
}
