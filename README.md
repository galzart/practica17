# BookTracker — система учёта прочитанных книг

ASP.NET Core Web API (.NET 8) + EF Core + SQLite.

## Структура
- `Models/`, `Data/` — сущности (Author, Genre, Book, ReadingRecord), DbContext, сид через Fluent API (ПЗ 17)
- `Repositories/` — generic-репозиторий, репозитории с Include, Unit of Work
- `Services/` — бизнес-логика и валидация (проверка связей, конфликты при удалении)
- `DTOs/` — DTO и атрибуты валидации
- `Mapping/` — методы расширения `ToDto()` / `ToEntity()`
- `Controllers/` — тонкие CRUD-контроллеры (без try-catch и бизнес-логики)
- `Middleware/` — `ExceptionHandlingMiddleware`, единый формат ошибок
- `REPORT.md` — сводная таблица запросов (ПЗ 18)

## Запуск
```bash
dotnet tool install --global dotnet-ef      # если ещё не установлен
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```
Swagger: https://localhost:<порт>/swagger
