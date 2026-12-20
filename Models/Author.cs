namespace BookTracker.Models;

public class Author
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Country { get; set; }
    public int? BirthYear { get; set; }

    public List<Book> Books { get; set; } = new();
}
