using BookTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<ReadingRecord> ReadingRecords => Set<ReadingRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(e =>
        {
            e.Property(a => a.FullName).IsRequired().HasMaxLength(200);
            e.Property(a => a.Country).HasMaxLength(100);
        });

        modelBuilder.Entity<Genre>(e =>
        {
            e.Property(g => g.Name).IsRequired().HasMaxLength(100);
            e.HasIndex(g => g.Name).IsUnique();
        });

        modelBuilder.Entity<Book>(e =>
        {
            e.Property(b => b.Title).IsRequired().HasMaxLength(300);

            e.HasOne(b => b.Author)
             .WithMany(a => a.Books)
             .HasForeignKey(b => b.AuthorId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(b => b.Genre)
             .WithMany(g => g.Books)
             .HasForeignKey(b => b.GenreId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ReadingRecord>(e =>
        {
            e.Property(r => r.Review).HasMaxLength(2000);

            e.HasOne(r => r.Book)
             .WithMany(b => b.ReadingRecords)
             .HasForeignKey(r => r.BookId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        Seed(modelBuilder);
    }

    private static void Seed(ModelBuilder mb)
    {
        mb.Entity<Author>().HasData(
            new Author { Id = 1, FullName = "Джейн Остин", Country = "Великобритания", BirthYear = 1775 },
            new Author { Id = 2, FullName = "Джордж С. Клейсон", Country = "США", BirthYear = 1874 },
            new Author { Id = 3, FullName = "Николас Спаркс", Country = "США", BirthYear = 1965 },
            new Author { Id = 4, FullName = "Антуан де Сент-Экзюпери", Country = "Франция", BirthYear = 1900 },
            new Author { Id = 5, FullName = "Пауло Коэльо", Country = "Бразилия", BirthYear = 1947 }
        );

        mb.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Классика", Description = "Классическая литература" },
            new Genre { Id = 2, Name = "Романтика", Description = "Романтическая проза о любви" },
            new Genre { Id = 3, Name = "Саморазвитие", Description = "Книги о финансах, успехе и личностном росте" },
            new Genre { Id = 4, Name = "Философия", Description = "Философская и притчевая проза" },
            new Genre { Id = 5, Name = "Драма", Description = "Драматические и эмоциональные истории" }
        );

        mb.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Гордость и предубеждение", PublishedYear = 1813, PageCount = 432, AuthorId = 1, GenreId = 1 },
            new Book { Id = 2, Title = "Самый богатый человек в Вавилоне", PublishedYear = 1926, PageCount = 160, AuthorId = 2, GenreId = 3 },
            new Book { Id = 3, Title = "Спеши любить", PublishedYear = 1999, PageCount = 240, AuthorId = 3, GenreId = 5 },
            new Book { Id = 4, Title = "Маленький принц", PublishedYear = 1943, PageCount = 96, AuthorId = 4, GenreId = 4 },
            new Book { Id = 5, Title = "Алхимик", PublishedYear = 1988, PageCount = 208, AuthorId = 5, GenreId = 4 }
        );

        mb.Entity<ReadingRecord>().HasData(
            new ReadingRecord { Id = 1, BookId = 1, StartDate = new DateTime(2026, 1, 5), FinishDate = new DateTime(2026, 1, 28), Rating = 10, Review = "Остроумно и трогательно. Классика на все времена." },
            new ReadingRecord { Id = 2, BookId = 2, StartDate = new DateTime(2026, 2, 1), FinishDate = new DateTime(2026, 2, 10), Rating = 8, Review = "Простые и мудрые правила обращения с деньгами." },
            new ReadingRecord { Id = 3, BookId = 3, StartDate = new DateTime(2026, 3, 3), FinishDate = new DateTime(2026, 3, 12), Rating = 9, Review = "Трогательная история о первой любви." },
            new ReadingRecord { Id = 4, BookId = 4, StartDate = new DateTime(2026, 4, 10), FinishDate = new DateTime(2026, 4, 12), Rating = 10, Review = "Глубоко и по-детски мудро. Перечитать бы ещё." },
            new ReadingRecord { Id = 5, BookId = 5, StartDate = new DateTime(2026, 12, 1), FinishDate = null, Rating = null, Review = null }
        );
    }
}

