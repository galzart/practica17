using BookTracker.DTOs;
using BookTracker.Models;

namespace BookTracker.Mapping;
public static class MappingExtensions
{
       public static AuthorDto ToDto(this Author a) =>
        new(a.Id, a.FullName, a.Country, a.BirthYear);

    public static Author ToEntity(this AuthorRequestDto d) =>
        new() { FullName = d.FullName.Trim(), Country = d.Country, BirthYear = d.BirthYear };

    public static GenreDto ToDto(this Genre g) =>
        new(g.Id, g.Name, g.Description);

    public static Genre ToEntity(this GenreRequestDto d) =>
        new() { Name = d.Name.Trim(), Description = d.Description };

    public static BookDto ToDto(this Book b) =>
        new(b.Id, b.Title, b.PublishedYear, b.PageCount,
            b.AuthorId, b.Author?.FullName, b.GenreId, b.Genre?.Name);

    public static Book ToEntity(this BookRequestDto d) =>
        new()
        {
            Title = d.Title.Trim(),
            PublishedYear = d.PublishedYear,
            PageCount = d.PageCount,
            AuthorId = d.AuthorId,
            GenreId = d.GenreId
        };

    public static ReadingRecordDto ToDto(this ReadingRecord r) =>
        new(r.Id, r.BookId, r.Book?.Title, r.StartDate, r.FinishDate,
            r.Rating, r.Review, r.FinishDate.HasValue);

    public static ReadingRecord ToEntity(this ReadingRecordRequestDto d) =>
        new()
        {
            BookId = d.BookId,
            StartDate = d.StartDate ?? default,
            FinishDate = d.FinishDate,
            Rating = d.Rating,
            Review = d.Review
        };
}
