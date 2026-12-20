namespace BookTracker.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int? PublishedYear { get; set; }
    public int PageCount { get; set; }

    public int AuthorId { get; set; }
    public Author? Author { get; set; }

    public int GenreId { get; set; }
    public Genre? Genre { get; set; }

    public List<ReadingRecord> ReadingRecords { get; set; } = new();
}
