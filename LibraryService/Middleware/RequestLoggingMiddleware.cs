using System.Text.Json;

namespace LibraryService.Middleware;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var requestId = context.TraceIdentifier;
        context.Items["RequestId"] = requestId;

        _logger.LogInformation("Начало обработки запроса {RequestId}: {Method} {Path} от {ClientIp}",
            requestId, context.Request.Method, context.Request.Path, context.Connection.RemoteIpAddress);

        // Логируем тело запроса для POST/PUT
        if (context.Request.Method == HttpMethods.Post || context.Request.Method == HttpMethods.Put)
        {
            context.Request.EnableBuffering();
            var body = await new StreamReader(context.Request.Body).ReadToEndAsync();
            context.Request.Body.Position = 0;
            _logger.LogInformation("Тело запроса {RequestId}: {Body}", requestId, body);
        }

        var originalResponseBodyStream = context.Response.Body;
        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        await _next(context);

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var responseBodyText = await new StreamReader(context.Response.Body).ReadToEndAsync();
        context.Response.Body.Seek(0, SeekOrigin.Begin);

        _logger.LogInformation("Завершение обработки запроса {RequestId}: статус {StatusCode}",
            requestId, context.Response.StatusCode);

        await responseBody.CopyToAsync(originalResponseBodyStream);
    }
}