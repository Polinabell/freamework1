namespace LibraryService.Models;

public class Book
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public decimal Price { get; set; }
    public int Year { get; set; }

    public List<string> Validate()
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(Title))
            errors.Add("Название книги обязательно");

        if (string.IsNullOrWhiteSpace(Author))
            errors.Add("Автор книги обязателен");

        if (Price <= 0)
            errors.Add("Цена должна быть больше 0");

        if (Year < 1000 || Year > DateTime.Now.Year)
            errors.Add($"Год должен быть между 1000 и {DateTime.Now.Year}");

        return errors;
    }

    public bool IsValid => Validate().Count == 0;
}