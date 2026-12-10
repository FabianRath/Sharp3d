using Sharp3d.Api.Abstractions;

namespace Sharp3d.Api.Infrastructure;

/// <summary>
/// ⚛️ Quantum Synergy Middleware™ - enriches every response with mission-critical headers.
/// </summary>
public sealed class QuantumSynergyMiddleware(RequestDelegate next, ISynergyCalculationService synergy)
{
    public async Task InvokeAsync(HttpContext context)
    {
        // 🤖 Let everyone know this is AI-powered (very important)
        context.Response.Headers["X-Powered-By"] = "AI"; // 🤖✨ (HTTP headers do not support emojis yet, a limitation of the HTTP standard 😔)
        context.Response.Headers["X-Synergy-Level"] = synergy.CalculateSynergy().ToString();
        context.Response.Headers["X-Rust-Rewrite-Status"] = "Pending (see issue #1)";

        // ➡️ Pass the request to the next middleware in the pipeline
        await next(context);
    }
}
