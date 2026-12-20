using System.ComponentModel.DataAnnotations;

namespace BookTracker.DTOs;

public record AuthorDto(int Id, string FullName, string? Country, int? BirthYear);

public class AuthorRequestDto
{
    [Required(ErrorMessage = "Поле 'FullName' обязательно для заполнения.")]
    [StringLength(200, ErrorMessage = "Поле 'FullName' не должно превышать 200 символов.")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "Поле 'Country' не должно превышать 100 символов.")]
    public string? Country { get; set; }

    [Range(1, 2100, ErrorMessage = "Поле 'BirthYear' должно быть от 1 до 2100.")]
    public int? BirthYear { get; set; }
}
