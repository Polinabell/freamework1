namespace LibraryService.Models;

/// <summary>
/// Единый формат ответа об ошибке
/// </summary>
public class ErrorResponse
{
    /// <summary>
    /// Код ошибки для идентификации типа проблемы
    /// </summary>
    public string ErrorCode { get; set; } = string.Empty;
    
    /// <summary>
    /// Человекочитаемое сообщение об ошибке
    /// </summary>
    public string Message { get; set; } = string.Empty;
    
    /// <summary>
    /// Уникальный идентификатор запроса для отслеживания в логах
    /// </summary>
    public string RequestId { get; set; } = string.Empty;
    
    /// <summary>
    /// HTTP статус код
    /// </summary>
    public int StatusCode { get; set; }
    
    /// <summary>
    /// Дополнительные детали ошибки (например, ошибки валидации)
    /// </summary>
    public string? Details { get; set; }
}

/// <summary>
/// Единый формат успешного ответа
/// </summary>
public class SuccessResponse<T>
{
    /// <summary>
    /// Полезная нагрузка ответа
    /// </summary>
    public T? Data { get; set; }
    
    /// <summary>
    /// Уникальный идентификатор запроса
    /// </summary>
    public string RequestId { get; set; } = string.Empty;
    
    /// <summary>
    /// Время выполнения запроса в миллисекундах
    /// </summary>
    public long ElapsedMilliseconds { get; set; }
}
