# Сводная таблица отчёта по запросам (ПЗ 18)

Проект BookTracker (ASP.NET Core Web API, .NET 8, EF Core, SQLite). Базовый адрес: `https://localhost:60133`.

Ошибки везде в едином формате: `title`, `status`, `detail`, `instance`, `traceId` (для 400 ещё `errors`).
Примеры составлены по тестовым данным проекта (`Data/AppDbContext.cs`). Для запросов, выполненных в Swagger, приведены реальные ответы вместе с `traceId`; в остальных примерах `traceId` сокращён до `00-…`.

## AuthorsController

| контроллер | endpoint | корректный ответ | ответ об ошибке |
|---|---|---|---|
| AuthorsController | **GET** /api/authors<br>(получить список авторов) | **Status:** 200 OK<br>Body:<br>`[{"id":1,"fullName":"Джейн Остин","country":"Великобритания","birthYear":1775},{"id":2,"fullName":"Джордж С. Клейсон","country":"США","birthYear":1874}]` | **Status:** 500 Internal Server Error<br>Body:<br>`{"title":"Internal Server Error","status":500,"detail":"Ошибка при работе с базой данных","instance":"/api/authors","traceId":"00-1234567890abcdef9876543210fedcba-00"}` |
| AuthorsController | **GET** /api/authors/{id}<br>(получить автора по ID) | **Status:** 200 OK<br>Body:<br>`{"id":1,"fullName":"Джейн Остин","country":"Великобритания","birthYear":1775}` | **Status:** 404 Not Found<br>Body:<br>`{"title":"Not Found","status":404,"detail":"Автор с ID 999 не найден.","instance":"/api/authors/999","traceId":"00-…"}` |
| AuthorsController | **POST** /api/authors<br>(создать автора) | **Status:** 201 Created<br>Body:<br>`{"id":6,"fullName":"Айзек Азимов","country":"США","birthYear":1920}` | **Status:** 400 Bad Request<br>Body:<br>`{"title":"Bad Request","status":400,"detail":"Ошибки валидации","instance":"/api/authors","traceId":"00-…","errors":{"FullName":["Поле 'FullName' обязательно для заполнения."]}}` |
| AuthorsController | **PUT** /api/authors/{id}<br>(обновить автора) | **Status:** 204 No Content<br>Body: пустое | **Status:** 404 Not Found<br>Body:<br>`{"title":"Not Found","status":404,"detail":"Автор с ID 999 не найден.","instance":"/api/authors/999","traceId":"00-…"}` |
| AuthorsController | **DELETE** /api/authors/{id}<br>(удалить автора) | **Status:** 204 No Content<br>Body: пустое | **Status:** 409 Conflict<br>Body:<br>`{"title":"Conflict","status":409,"detail":"Нельзя удалить автора: у него есть книги.","instance":"/api/Authors/1","traceId":"00-7e2f3eb4fc2a1f38d74253afc8f68703-72d00143ac2147e2-00"}` |

## GenresController

| контроллер | endpoint | корректный ответ | ответ об ошибке |
|---|---|---|---|
| GenresController | **GET** /api/genres<br>(получить список жанров) | **Status:** 200 OK<br>Body:<br>`[{"id":2,"name":"Романтика","description":"Романтическая проза о любви"},{"id":4,"name":"Философия","description":"Философская и притчевая проза"}]` | **Status:** 500 Internal Server Error<br>Body:<br>`{"title":"Internal Server Error","status":500,"detail":"Ошибка при работе с базой данных","instance":"/api/genres","traceId":"00-1234567890abcdef9876543210fedcba-00"}` |
| GenresController | **GET** /api/genres/{id}<br>(получить жанр по ID) | **Status:** 200 OK<br>Body:<br>`{"id":4,"name":"Философия","description":"Философская и притчевая проза"}` | **Status:** 404 Not Found<br>Body:<br>`{"title":"Not Found","status":404,"detail":"Жанр с ID 999 не найден.","instance":"/api/genres/999","traceId":"00-…"}` |
| GenresController | **POST** /api/genres<br>(создать жанр) | **Status:** 201 Created<br>Body:<br>`{"id":6,"name":"string","description":"string"}` | **Status:** 409 Conflict<br>Body:<br>`{"title":"Conflict","status":409,"detail":"Жанр 'Драма' уже существует.","instance":"/api/genres","traceId":"00-…"}` |
| GenresController | **PUT** /api/genres/{id}<br>(обновить жанр) | **Status:** 204 No Content<br>Body: пустое | **Status:** 409 Conflict<br>Body:<br>`{"title":"Conflict","status":409,"detail":"Жанр 'string' уже существует.","instance":"/api/Genres/1","traceId":"00-6ae8a94a30d80ce04081ef8ac5a7c03d-c1638e35aa43eabe-00"}` |
| GenresController | **DELETE** /api/genres/{id}<br>(удалить жанр) | **Status:** 204 No Content<br>Body: пустое | **Status:** 409 Conflict<br>Body:<br>`{"title":"Conflict","status":409,"detail":"Нельзя удалить жанр: в нём есть книги.","instance":"/api/genres/4","traceId":"00-…"}` |

## BooksController

| контроллер | endpoint | корректный ответ | ответ об ошибке |
|---|---|---|---|
| BooksController | **GET** /api/books<br>(получить список книг) | **Status:** 200 OK<br>Body:<br>`[{"id":3,"title":"Спеши любить","publishedYear":1999,"pageCount":240,"authorId":3,"authorName":"Николас Спаркс","genreId":5,"genreName":"Драма"},{"id":4,"title":"Маленький принц","publishedYear":1943,"pageCount":96,"authorId":4,"authorName":"Антуан де Сент-Экзюпери","genreId":4,"genreName":"Философия"}]` | **Status:** 500 Internal Server Error<br>Body:<br>`{"title":"Internal Server Error","status":500,"detail":"Ошибка при работе с базой данных","instance":"/api/books","traceId":"00-1234567890abcdef9876543210fedcba-00"}` |
| BooksController | **GET** /api/books/{id}<br>(получить книгу по ID) | **Status:** 200 OK<br>Body:<br>`{"id":4,"title":"Маленький принц","publishedYear":1943,"pageCount":96,"authorId":4,"authorName":"Антуан де Сент-Экзюпери","genreId":4,"genreName":"Философия"}` | **Status:** 404 Not Found<br>Body:<br>`{"title":"Not Found","status":404,"detail":"Книга с ID 999 не найдена.","instance":"/api/books/999","traceId":"00-…"}` |
| BooksController | **POST** /api/books<br>(добавить книгу) | **Status:** 201 Created<br>Body:<br>`{"id":6,"title":"Дневник памяти","publishedYear":1996,"pageCount":256,"authorId":3,"authorName":"Николас Спаркс","genreId":2,"genreName":"Романтика"}` | **Status:** 400 Bad Request<br>Body:<br>`{"title":"Bad Request","status":400,"detail":"Ошибки валидации","instance":"/api/Books","traceId":"00-fc9d858fceecffc2397f60f52d879902-04c6368b3c12daf7-00","errors":{"AuthorId":["Автор с ID 2147483647 не найден."],"GenreId":["Жанр с ID 2147483647 не найден."]}}` |
| BooksController | **PUT** /api/books/{id}<br>(обновить книгу) | **Status:** 204 No Content<br>Body: пустое | **Status:** 400 Bad Request<br>Body:<br>`{"title":"Bad Request","status":400,"detail":"Ошибки валидации","instance":"/api/Books/2","traceId":"00-631fd200c2c4c361c54bb84ab2728042-2098c7670568ef22-00","errors":{"AuthorId":["Автор с ID 2147483647 не найден."],"GenreId":["Жанр с ID 2147483647 не найден."]}}` |
| BooksController | **DELETE** /api/books/{id}<br>(удалить книгу и её записи о прочтении) | **Status:** 204 No Content<br>Body: пустое | **Status:** 404 Not Found<br>Body:<br>`{"title":"Not Found","status":404,"detail":"Книга с ID 1 не найдена.","instance":"/api/Books/1","traceId":"00-dab6fa752f0ac582186ad9bf7b1c0b6f-ac3357aac4ecacbc-00"}` |

## ReadingRecordsController

| контроллер | endpoint | корректный ответ | ответ об ошибке |
|---|---|---|---|
| ReadingRecordsController | **GET** /api/readingrecords<br>(получить все записи о прочтении) | **Status:** 200 OK<br>Body:<br>`[{"id":3,"bookId":3,"bookTitle":"Спеши любить","startDate":"2026-03-03T00:00:00","finishDate":"2026-03-12T00:00:00","rating":9,"review":"Трогательная история о первой любви.","isFinished":true},{"id":5,"bookId":5,"bookTitle":"Алхимик","startDate":"2026-12-01T00:00:00","finishDate":null,"rating":null,"review":null,"isFinished":false}]` | **Status:** 500 Internal Server Error<br>Body:<br>`{"title":"Internal Server Error","status":500,"detail":"Ошибка при работе с базой данных","instance":"/api/readingrecords","traceId":"00-1234567890abcdef9876543210fedcba-00"}` |
| ReadingRecordsController | **GET** /api/readingrecords/{id}<br>(получить запись по ID) | **Status:** 200 OK<br>Body:<br>`{"id":3,"bookId":3,"bookTitle":"Спеши любить","startDate":"2026-03-03T00:00:00","finishDate":"2026-03-12T00:00:00","rating":9,"review":"Трогательная история о первой любви.","isFinished":true}` | **Status:** 404 Not Found<br>Body:<br>`{"title":"Not Found","status":404,"detail":"Запись о прочтении с ID 1 не найдена.","instance":"/api/ReadingRecords/1","traceId":"00-43499e2b9b59e7fa6a830a17d84c6a7f-67160cdb8da01f71-00"}` |
| ReadingRecordsController | **POST** /api/readingrecords<br>(добавить запись о прочтении) | **Status:** 201 Created<br>Body:<br>`{"id":6,"bookId":4,"bookTitle":"Маленький принц","startDate":"2026-12-10T00:00:00","finishDate":null,"rating":null,"review":null,"isFinished":false}` | **Status:** 400 Bad Request<br>Body:<br>`{"title":"Bad Request","status":400,"detail":"Ошибки валидации","instance":"/api/ReadingRecords","traceId":"00-74031fc0822cba68d7f2c009bfa66eee-7489e717219b6870-00","errors":{"BookId":["Книга с ID 2147483647 не найдена."]}}` |
| ReadingRecordsController | **PUT** /api/readingrecords/{id}<br>(обновить запись) | **Status:** 204 No Content<br>Body: пустое | **Status:** 400 Bad Request<br>Body:<br>`{"title":"Bad Request","status":400,"detail":"Ошибки валидации","instance":"/api/ReadingRecords/4","traceId":"00-cee5ff1e521acc6934380dbb9913b14d-66b9f53c41f9bf65-00","errors":{"BookId":["Книга с ID 2147483647 не найдена."]}}` |
| ReadingRecordsController | **DELETE** /api/readingrecords/{id}<br>(удалить запись) | **Status:** 204 No Content<br>Body: пустое | **Status:** 404 Not Found<br>Body:<br>`{"title":"Not Found","status":404,"detail":"Запись о прочтении с ID 1 не найдена.","instance":"/api/ReadingRecords/1","traceId":"00-e02b071ab8ce3df026296428dd0cb853-881ffab097fefced-00"}` |

Подробный отчёт с результатами тестирования и рисунками: `Отчёт ПЗ 18` (файл Word).
