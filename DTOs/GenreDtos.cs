using System.ComponentModel.DataAnnotations;

namespace BookTracker.DTOs;

public record GenreDto(int Id, string Name, string? Description);

public class GenreRequestDto
{
    [Required(ErrorMessage = "Поле 'Name' обязательно для заполнения.")]
    [StringLength(100, ErrorMessage = "Поле 'Name' не должно превышать 100 символов.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Поле 'Description' не должно превышать 500 символов.")]
    public string? Description { get; set; }
}
