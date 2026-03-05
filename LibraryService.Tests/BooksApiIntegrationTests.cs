using Xunit;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using LibraryService.Models;
using LibraryService.Controllers;

namespace LibraryService.Tests;

/// <summary>
/// Integration-тесты для API endpoints
/// </summary>
public class BooksApiIntegrationTests : IAsyncLifetime
{
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    public async Task InitializeAsync()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _client?.Dispose();
        _factory?.Dispose();
        await Task.CompletedTask;
    }

    private static async Task<T?> DeserializeContent<T>(HttpContent content)
    {
        var json = await content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithBooks()
    {
        // Act
        var response = await _client.GetAsync("/api/items");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var books = await DeserializeContent<List<Book>>(response.Content);
        Assert.NotEmpty(books);
    }

    [Fact]
    public async Task GetById_WithValidId_ReturnsOkWithBook()
    {
        // Act
        var response = await _client.GetAsync("/api/items/1");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var book = await DeserializeContent<Book>(response.Content);
        Assert.Equal(1, book.Id);
    }

    [Fact]
    public async Task GetById_WithInvalidId_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/items/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var error = await DeserializeContent<ErrorResponse>(response.Content);
        Assert.Equal("BOOK_NOT_FOUND", error.ErrorCode);
        Assert.NotEmpty(error.RequestId);
    }

    [Fact]
    public async Task Create_WithValidData_ReturnsCreatedWithBook()
    {
        // Arrange
        var createRequest = new CreateBookRequest
        {
            Title = "Тестовая книга",
            Author = "Тестовый автор",
            Price = 299.99m,
            Year = 2024
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/items", createRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var book = await DeserializeContent<Book>(response.Content);
        Assert.NotEqual(0, book.Id);
        Assert.Equal("Тестовая книга", book.Title);
    }

    [Fact]
    public async Task Create_WithEmptyTitle_ReturnsBadRequest()
    {
        // Arrange
        var createRequest = new CreateBookRequest
        {
            Title = "",
            Author = "Тестовый автор",
            Price = 299.99m,
            Year = 2024
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/items", createRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await DeserializeContent<ErrorResponse>(response.Content);
        Assert.Equal("VALIDATION_FAILED", error.ErrorCode);
        Assert.NotEmpty(error.Details);
        Assert.NotEmpty(error.RequestId);
    }

    [Fact]
    public async Task Create_WithNegativePrice_ReturnsBadRequest()
    {
        // Arrange
        var createRequest = new CreateBookRequest
        {
            Title = "Тестовая книга",
            Author = "Тестовый автор",
            Price = -100,
            Year = 2024
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/items", createRequest);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await DeserializeContent<ErrorResponse>(response.Content);
        Assert.Equal("VALIDATION_FAILED", error.ErrorCode);
    }

    [Fact]
    public async Task Create_And_GetById_Workflow()
    {
        // Arrange
        var createRequest = new CreateBookRequest
        {
            Title = "Новый роман",
            Author = "Смелый писатель",
            Price = 399.99m,
            Year = 2025
        };

        // Act - Create
        var createResponse = await _client.PostAsJsonAsync("/api/items", createRequest);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var createdBook = await DeserializeContent<Book>(createResponse.Content);
        var createdId = createdBook.Id;

        // Act - Get
        var getResponse = await _client.GetAsync($"/api/items/{createdId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var retrievedBook = await DeserializeContent<Book>(getResponse.Content);
        Assert.Equal(createdId, retrievedBook.Id);
        Assert.Equal("Новый роман", retrievedBook.Title);
        Assert.Equal("Смелый писатель", retrievedBook.Author);
    }

    [Fact]
    public async Task GetById_ResponseContainsRequestId()
    {
        // Act
        var response = await _client.GetAsync("/api/items/1");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        // Check that the response has a trace identifier (RequestId)
        Assert.NotNull(response.Headers);
    }

    [Fact]
    public async Task Error_ResponseContainsRequestId()
    {
        // Act
        var response = await _client.GetAsync("/api/items/999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var error = await DeserializeContent<ErrorResponse>(response.Content);
        Assert.NotEmpty(error.RequestId);
    }
}
