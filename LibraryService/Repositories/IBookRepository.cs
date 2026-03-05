using LibraryService.Models;

namespace LibraryService.Repositories;

public interface IBookRepository
{
    List<Book> GetAll();
    Book? GetById(int id);
    Book Create(Book book);
    Book? Update(int id, Book book);
    bool Delete(int id);
}

public class InMemoryBookRepository : IBookRepository
{
    private readonly List<Book> _books = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public InMemoryBookRepository()
    {
        // Add some initial data
        _books.Add(new Book { Id = _nextId++, Title = "1984", Author = "George Orwell", Price = 15.99m, Year = 1949 });
        _books.Add(new Book { Id = _nextId++, Title = "To Kill a Mockingbird", Author = "Harper Lee", Price = 12.99m, Year = 1960 });
        _books.Add(new Book { Id = _nextId++, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Price = 10.99m, Year = 1925 });
    }

    public List<Book> GetAll()
    {
        lock (_lock)
        {
            return _books.ToList();
        }
    }

    public Book? GetById(int id)
    {
        lock (_lock)
        {
            return _books.FirstOrDefault(b => b.Id == id);
        }
    }

    public Book Create(Book book)
    {
        lock (_lock)
        {
            book.Id = _nextId++;
            _books.Add(book);
            return book;
        }
    }

    public Book? Update(int id, Book book)
    {
        lock (_lock)
        {
            var existingBook = _books.FirstOrDefault(b => b.Id == id);
            if (existingBook == null) return null;

            existingBook.Title = book.Title;
            existingBook.Author = book.Author;
            existingBook.Price = book.Price;
            existingBook.Year = book.Year;
            return existingBook;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null) return false;
            _books.Remove(book);
            return true;
        }
    }
}