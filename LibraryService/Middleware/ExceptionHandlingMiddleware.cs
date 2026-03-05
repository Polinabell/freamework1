using LibraryService.Models;
using System.Text.Json;

namespace LibraryService.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var requestId = context.Items["RequestId"] as string ?? "unknown";
            _logger.LogError(ex, "Необработанное исключение в запросе {RequestId}: {Message}", requestId, ex.Message);

            var errorResponse = MapExceptionToErrorResponse(ex, requestId);
            context.Response.StatusCode = errorResponse.StatusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(errorResponse);
        }
    }

    private ErrorResponse MapExceptionToErrorResponse(Exception ex, string requestId)
    {
        return ex switch
        {
            ArgumentException => new ErrorResponse
            {
                RequestId = requestId,
                StatusCode = StatusCodes.Status400BadRequest,
                Message = "Неверные аргументы запроса",
                Details = ex.Message
            },
            KeyNotFoundException => new ErrorResponse
            {
                RequestId = requestId,
                StatusCode = StatusCodes.Status404NotFound,
                Message = "Ресурс не найден",
                Details = ex.Message
            },
            _ => new ErrorResponse
            {
                RequestId = requestId,
                StatusCode = StatusCodes.Status500InternalServerError,
                Message = "Внутренняя ошибка сервера",
                Details = ex.Message
            }
        };
    }
}