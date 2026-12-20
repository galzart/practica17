using System.ComponentModel.DataAnnotations;

namespace BookTracker.DTOs;

public record ReadingRecordDto(
    int Id,
    int BookId,
    string? BookTitle,
    DateTime StartDate,
    DateTime? FinishDate,
    int? Rating,
    string? Review,
    bool IsFinished);

public class ReadingRecordRequestDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный 'BookId'.")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Поле 'StartDate' обязательно для заполнения.")]
    public DateTime? StartDate { get; set; }

    public DateTime? FinishDate { get; set; }

    [Range(1, 10, ErrorMessage = "Оценка должна быть от 1 до 10.")]
    public int? Rating { get; set; }

    [StringLength(2000, ErrorMessage = "Поле 'Review' не должно превышать 2000 символов.")]
    public string? Review { get; set; }
}
