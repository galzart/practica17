namespace BookTracker.Models;

public class ReadingRecord
{
    public int Id { get; set; }

    public int BookId { get; set; }
    public Book? Book { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime? FinishDate { get; set; }

    public int? Rating { get; set; }
    public string? Review { get; set; }
}
