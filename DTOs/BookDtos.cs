using System.ComponentModel.DataAnnotations;

namespace BookTracker.DTOs;

public record BookDto(
    int Id,
    string Title,
    int? PublishedYear,
    int PageCount,
    int AuthorId,
    string? AuthorName,
    int GenreId,
    string? GenreName);

public class BookRequestDto
{
    [Required(ErrorMessage = "Поле 'Title' обязательно для заполнения.")]
    [StringLength(300, ErrorMessage = "Поле 'Title' не должно превышать 300 символов.")]
    public string Title { get; set; } = string.Empty;

    [Range(1, 2100, ErrorMessage = "Поле 'PublishedYear' должно быть от 1 до 2100.")]
    public int? PublishedYear { get; set; }

    [Range(1, 100000, ErrorMessage = "Количество страниц должно быть от 1 до 100000.")]
    public int PageCount { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный 'AuthorId'.")]
    public int AuthorId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный 'GenreId'.")]
    public int GenreId { get; set; }
}
