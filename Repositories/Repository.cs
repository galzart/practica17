using System.Linq.Expressions;
using BookTracker.Data;
using BookTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly DbSet<T> Set;

    public Repository(AppDbContext context)
    {
        Set = context.Set<T>();
    }

    protected virtual IQueryable<T> Query() => Set;

    public virtual Task<List<T>> GetAllAsync(CancellationToken ct = default) =>
        Query().AsNoTracking().OrderBy(e => EF.Property<int>(e, "Id")).ToListAsync(ct);

    public virtual Task<T?> GetByIdAsync(int id, CancellationToken ct = default) =>
        Query().FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id, ct);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default) =>
        Set.AnyAsync(predicate, ct);

    public async Task AddAsync(T entity, CancellationToken ct = default) =>
        await Set.AddAsync(entity, ct);

    public void Remove(T entity) => Set.Remove(entity);
}

public class BookRepository : Repository<Book>
{
    public BookRepository(AppDbContext context) : base(context) { }

    protected override IQueryable<Book> Query() =>
        Set.Include(b => b.Author).Include(b => b.Genre);
}

public class ReadingRecordRepository : Repository<ReadingRecord>
{
    public ReadingRecordRepository(AppDbContext context) : base(context) { }

    protected override IQueryable<ReadingRecord> Query() =>
        Set.Include(r => r.Book);
}
