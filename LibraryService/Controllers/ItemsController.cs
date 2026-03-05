using LibraryService.Models;
using LibraryService.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LibraryService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ItemsController : ControllerBase
{
    private readonly IBookRepository _bookRepository;
    private readonly ILogger<ItemsController> _logger;

    public ItemsController(IBookRepository bookRepository, ILogger<ItemsController> logger)
    {
        _bookRepository = bookRepository;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Book>> GetAll()
    {
        var requestId = HttpContext.Items["RequestId"] as string ?? "unknown";
        _logger.LogInformation("Получение всех книг для запроса {RequestId}", requestId);

        var books = _bookRepository.GetAll();
        return Ok(books);
    }

    [HttpGet("{id}")]
    public ActionResult<Book> GetById(int id)
    {
        var requestId = HttpContext.Items["RequestId"] as string ?? "unknown";
        _logger.LogInformation("Получение книги с ID {Id} для запроса {RequestId}", id, requestId);

        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            _logger.LogWarning("Книга с ID {Id} не найдена для запроса {RequestId}", id, requestId);
            return NotFound(new ErrorResponse
            {
                ErrorCode = "BOOK_NOT_FOUND",
                Message = $"Книга с ID {id} не найдена",
                RequestId = requestId,
                StatusCode = 404
            });
        }

        return Ok(book);
    }

    [HttpPost]
    public ActionResult<Book> Create([FromBody] CreateBookRequest request)
    {
        var requestId = HttpContext.Items["RequestId"] as string ?? "unknown";
        _logger.LogInformation("Создание новой книги для запроса {RequestId}", requestId);

        var book = new Book
        {
            Title = request.Title,
            Author = request.Author,
            Price = request.Price,
            Year = request.Year
        };

        var validationErrors = book.Validate();
        if (validationErrors.Any())
        {
            _logger.LogWarning("Валидация не пройдена для запроса {RequestId}: {Errors}", requestId, string.Join(", ", validationErrors));
            return BadRequest(new ErrorResponse
            {
                ErrorCode = "VALIDATION_FAILED",
                Message = "Данные книги не прошли валидацию",
                RequestId = requestId,
                StatusCode = 400,
                Details = string.Join("; ", validationErrors)
            });
        }

        var createdBook = _bookRepository.Create(book);
        _logger.LogInformation("Книга создана с ID {Id} для запроса {RequestId}", createdBook.Id, requestId);

        return CreatedAtAction(nameof(GetById), new { id = createdBook.Id }, createdBook);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var requestId = HttpContext.Items["RequestId"] as string ?? "unknown";
        _logger.LogInformation("Удаление книги с ID {Id} для запроса {RequestId}", id, requestId);

        var book = _bookRepository.GetById(id);
        if (book == null)
        {
            _logger.LogWarning("Книга с ID {Id} не найдена для удаления, запрос {RequestId}", id, requestId);
            return NotFound(new ErrorResponse
            {
                ErrorCode = "BOOK_NOT_FOUND",
                Message = $"Книга с ID {id} не найдена",
                RequestId = requestId,
                StatusCode = 404
            });
        }

        _bookRepository.Delete(id);
        _logger.LogInformation("Книга с ID {Id} удалена для запроса {RequestId}", id, requestId);

        return NoContent();
    }
}

public class CreateBookRequest
{
    public required string Title { get; set; }
    public required string Author { get; set; }
    public decimal Price { get; set; }
    public int Year { get; set; }
}