using System.Diagnostics;

namespace BugTracker.Api.Middlewares;

// Her isteğin süresini ölçer, yanıt başlığına ve loga yazar
public class RequestTimingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _logger;

    public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        // Başlık, yanıt istemciye gitmeden hemen önce eklenir
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Response-Time-Ms"] = stopwatch.ElapsedMilliseconds.ToString();
            _logger.LogInformation("HTTP {Method} {Path} -> {StatusCode} ({Elapsed} ms)",
                context.Request.Method, context.Request.Path.Value, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
            return Task.CompletedTask;
        });

        await _next(context);
    }
}
