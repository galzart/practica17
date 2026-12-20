ASP.NET Core Web API (.NET 8) + EF Core + SQLite.

- **Author** 1 — * **Book**
- **Genre** 1 — * **Book**
- **Book** 1 — * **ReadingRecord** (дата начала/окончания, оценка, отзыв)

Тестовые данные (по 5 записей на сущность) заданы через Fluent API (`HasData`) в `Data/AppDbContext.cs`.
Строка подключения — в `appsettings.json` (`ConnectionStrings:DefaultConnection`).

```bash
dotnet tool install --global dotnet-ef      # если ещё не установлен
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```
Swagger: https://localhost:<порт>/swagger
