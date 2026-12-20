using BookTracker.Exceptions;
using BookTracker.Models;
using BookTracker.Repositories;

namespace BookTracker.Services;

public interface ICrudService<T> where T : class
{
    Task<List<T>> GetAllAsync(CancellationToken ct = default);
    Task<T> GetByIdAsync(int id, CancellationToken ct = default);
    Task<T> CreateAsync(T entity, CancellationToken ct = default);
    Task UpdateAsync(int id, T changes, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

public interface IAuthorService : ICrudService<Author> { }
public interface IGenreService : ICrudService<Genre> { }
public interface IBookService : ICrudService<Book> { }
public interface IReadingRecordService : ICrudService<ReadingRecord> { }

public class AuthorService : IAuthorService
{
    private readonly IUnitOfWork _uow;
    public AuthorService(IUnitOfWork uow) => _uow = uow;

    public Task<List<Author>> GetAllAsync(CancellationToken ct = default) =>
        _uow.Authors.GetAllAsync(ct);

    public async Task<Author> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _uow.Authors.GetByIdAsync(id, ct)
        ?? throw new NotFoundException($"Автор с ID {id} не найден.");

    public async Task<Author> CreateAsync(Author entity, CancellationToken ct = default)
    {
        entity.Id = 0;
        await _uow.Authors.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateAsync(int id, Author changes, CancellationToken ct = default)
    {
        var existing = await GetByIdAsync(id, ct);
        existing.FullName = changes.FullName;
        existing.Country = changes.Country;
        existing.BirthYear = changes.BirthYear;
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var existing = await GetByIdAsync(id, ct);
        if (await _uow.Books.AnyAsync(b => b.AuthorId == id, ct))
            throw new ConflictException("Нельзя удалить автора: у него есть книги.");

        _uow.Authors.Remove(existing);
        await _uow.SaveChangesAsync(ct);
    }
}

public class GenreService : IGenreService
{
    private readonly IUnitOfWork _uow;
    public GenreService(IUnitOfWork uow) => _uow = uow;

    public Task<List<Genre>> GetAllAsync(CancellationToken ct = default) =>
        _uow.Genres.GetAllAsync(ct);

    public async Task<Genre> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _uow.Genres.GetByIdAsync(id, ct)
        ?? throw new NotFoundException($"Жанр с ID {id} не найден.");

    public async Task<Genre> CreateAsync(Genre entity, CancellationToken ct = default)
    {
        if (await _uow.Genres.AnyAsync(g => g.Name == entity.Name, ct))
            throw new ConflictException($"Жанр '{entity.Name}' уже существует.");

        entity.Id = 0;
        await _uow.Genres.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateAsync(int id, Genre changes, CancellationToken ct = default)
    {
        var existing = await GetByIdAsync(id, ct);
        if (await _uow.Genres.AnyAsync(g => g.Name == changes.Name && g.Id != id, ct))
            throw new ConflictException($"Жанр '{changes.Name}' уже существует.");

        existing.Name = changes.Name;
        existing.Description = changes.Description;
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var existing = await GetByIdAsync(id, ct);
        if (await _uow.Books.AnyAsync(b => b.GenreId == id, ct))
            throw new ConflictException("Нельзя удалить жанр: в нём есть книги.");

        _uow.Genres.Remove(existing);
        await _uow.SaveChangesAsync(ct);
    }
}

public class BookService : IBookService
{
    private readonly IUnitOfWork _uow;
    public BookService(IUnitOfWork uow) => _uow = uow;

    public Task<List<Book>> GetAllAsync(CancellationToken ct = default) =>
        _uow.Books.GetAllAsync(ct);

    public async Task<Book> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _uow.Books.GetByIdAsync(id, ct)
        ?? throw new NotFoundException($"Книга с ID {id} не найдена.");

    public async Task<Book> CreateAsync(Book entity, CancellationToken ct = default)
    {
        await ValidateReferencesAsync(entity, ct);

        entity.Id = 0;
        await _uow.Books.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        // перечитываем, чтобы подтянуть автора и жанр
        return await GetByIdAsync(entity.Id, ct);
    }

    public async Task UpdateAsync(int id, Book changes, CancellationToken ct = default)
    {
        var existing = await GetByIdAsync(id, ct);
        await ValidateReferencesAsync(changes, ct);

        existing.Title = changes.Title;
        existing.PublishedYear = changes.PublishedYear;
        existing.PageCount = changes.PageCount;
        existing.AuthorId = changes.AuthorId;
        existing.GenreId = changes.GenreId;
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var existing = await GetByIdAsync(id, ct);
        _uow.Books.Remove(existing); // записи о прочтении удалятся каскадно
        await _uow.SaveChangesAsync(ct);
    }

    private async Task ValidateReferencesAsync(Book book, CancellationToken ct)
    {
        var errors = new Dictionary<string, string[]>();

        if (!await _uow.Authors.AnyAsync(a => a.Id == book.AuthorId, ct))
            errors["AuthorId"] = new[] { $"Автор с ID {book.AuthorId} не найден." };

        if (!await _uow.Genres.AnyAsync(g => g.Id == book.GenreId, ct))
            errors["GenreId"] = new[] { $"Жанр с ID {book.GenreId} не найден." };

        if (errors.Count > 0)
            throw new ValidationFailedException(errors);
    }
}

public class ReadingRecordService : IReadingRecordService
{
    private readonly IUnitOfWork _uow;
    public ReadingRecordService(IUnitOfWork uow) => _uow = uow;

    public Task<List<ReadingRecord>> GetAllAsync(CancellationToken ct = default) =>
        _uow.ReadingRecords.GetAllAsync(ct);

    public async Task<ReadingRecord> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _uow.ReadingRecords.GetByIdAsync(id, ct)
        ?? throw new NotFoundException($"Запись о прочтении с ID {id} не найдена.");

    public async Task<ReadingRecord> CreateAsync(ReadingRecord entity, CancellationToken ct = default)
    {
        await ValidateAsync(entity, ct);

        entity.Id = 0;
        await _uow.ReadingRecords.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);

        return await GetByIdAsync(entity.Id, ct);
    }

    public async Task UpdateAsync(int id, ReadingRecord changes, CancellationToken ct = default)
    {
        var existing = await GetByIdAsync(id, ct);
        await ValidateAsync(changes, ct);

        existing.BookId = changes.BookId;
        existing.StartDate = changes.StartDate;
        existing.FinishDate = changes.FinishDate;
        existing.Rating = changes.Rating;
        existing.Review = changes.Review;
        await _uow.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var existing = await GetByIdAsync(id, ct);
        _uow.ReadingRecords.Remove(existing);
        await _uow.SaveChangesAsync(ct);
    }

    private async Task ValidateAsync(ReadingRecord record, CancellationToken ct)
    {
        var errors = new Dictionary<string, string[]>();

        if (!await _uow.Books.AnyAsync(b => b.Id == record.BookId, ct))
            errors["BookId"] = new[] { $"Книга с ID {record.BookId} не найдена." };

        if (record.FinishDate.HasValue && record.FinishDate.Value < record.StartDate)
            errors["FinishDate"] = new[] { "Дата окончания не может быть раньше даты начала." };

        if (errors.Count > 0)
            throw new ValidationFailedException(errors);
    }
}
