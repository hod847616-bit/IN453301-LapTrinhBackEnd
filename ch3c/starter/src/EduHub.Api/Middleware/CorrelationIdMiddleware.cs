using Serilog.Context;

namespace EduHub.Api.Middleware;

/// <summary>
/// Gives every request a correlation id: reuse the one sent by the client (X-Correlation-Id) or create a new one,
/// echo it in the response, and attach it to every log event written while the request is handled.
/// </summary>
public class CorrelationIdMiddleware
{
    public const string HeaderName = "X-Correlation-Id";

    private readonly RequestDelegate _next;
    public CorrelationIdMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext ctx)
    {
        var raw = ctx.Request.Headers[HeaderName].FirstOrDefault();
        var id = IsSafe(raw) ? raw! : Guid.NewGuid().ToString("N");
        ctx.Response.Headers[HeaderName] = id;

        using (LogContext.PushProperty("CorrelationId", id))
        {
            await _next(ctx);
        }
    }

    private static bool IsSafe(string? value)
        => !string.IsNullOrEmpty(value)
           && value.Length <= 64
           && value.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
}
