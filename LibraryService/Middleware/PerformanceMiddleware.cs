namespace LibraryService.Middleware;

public class PerformanceMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PerformanceMiddleware> _logger;

    public PerformanceMiddleware(RequestDelegate next, ILogger<PerformanceMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        await _next(context);
        stopwatch.Stop();

        var requestId = context.Items["RequestId"] as string ?? "unknown";
        _logger.LogInformation("Метрика производительности для запроса {RequestId}: {Method} {Path} - {ElapsedMilliseconds} мс",
            requestId, context.Request.Method, context.Request.Path, stopwatch.ElapsedMilliseconds);
    }
}