using BookTracker.Data;
using BookTracker.Models;

namespace BookTracker.Repositories;

public interface IUnitOfWork
{
    IRepository<Author> Authors { get; }
    IRepository<Genre> Genres { get; }
    IRepository<Book> Books { get; }
    IRepository<ReadingRecord> ReadingRecords { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Authors = new Repository<Author>(context);
        Genres = new Repository<Genre>(context);
        Books = new BookRepository(context);
        ReadingRecords = new ReadingRecordRepository(context);
    }

    public IRepository<Author> Authors { get; }
    public IRepository<Genre> Genres { get; }
    public IRepository<Book> Books { get; }
    public IRepository<ReadingRecord> ReadingRecords { get; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
