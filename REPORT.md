# Сводная таблица отчёта по запросам (ПЗ 18)

Базовый адрес: `https://localhost:<порт>`. Ошибки везде в едином формате: `title`, `status`, `detail`, `instance`, `traceId` (+ `errors` для 400).
Примеры ответов составлены по тестовым данным из ПЗ 17. Значения `traceId` в реальных ответах будут другими.

## AuthorsController

| контроллер | endpoint | корректный ответ | ответ об ошибке |
|---|---|---|---|
| AuthorsController | **GET** /api/authors<br>(список авторов) | **200 OK**<br>`[{"id":1,"fullName":"Фёдор Достоевский","country":"Россия","birthYear":1821},{"id":2,"fullName":"Михаил Булгаков","country":"Россия","birthYear":1891}]` | **500 Internal Server Error**<br>`{"title":"Internal Server Error","status":500,"detail":"Ошибка при работе с базой данных","instance":"/api/authors","traceId":"00-1234567890abcdef9876543210fedcba-00"}` |
| AuthorsController | **GET** /api/authors/{id}<br>(автор по ID) | **200 OK**<br>`{"id":3,"fullName":"Джордж Оруэлл","country":"Великобритания","birthYear":1903}` | **404 Not Found**<br>`{"title":"Not Found","status":404,"detail":"Автор с ID 999 не найден.","instance":"/api/authors/999","traceId":"..."}` |
| AuthorsController | **POST** /api/authors<br>(создать автора) | **201 Created** (+ заголовок `Location: /api/authors/6`)<br>`{"id":6,"fullName":"Айзек Азимов","country":"США","birthYear":1920}` | **400 Bad Request**<br>`{"title":"Bad Request","status":400,"detail":"Ошибки валидации","instance":"/api/authors","traceId":"...","errors":{"FullName":["Поле 'FullName' обязательно для заполнения."]}}` |
| AuthorsController | **PUT** /api/authors/{id}<br>(обновить автора) | **204 No Content**<br>тело пустое | **404 Not Found**<br>`{"title":"Not Found","status":404,"detail":"Автор с ID 999 не найден.","instance":"/api/authors/999","traceId":"..."}` |
| AuthorsController | **DELETE** /api/authors/{id}<br>(удалить автора) | **204 No Content**<br>тело пустое | **409 Conflict**<br>`{"title":"Conflict","status":409,"detail":"Нельзя удалить автора: у него есть книги.","instance":"/api/authors/1","traceId":"..."}` |

## GenresController

| контроллер | endpoint | корректный ответ | ответ об ошибке |
|---|---|---|---|
| GenresController | **GET** /api/genres<br>(список жанров) | **200 OK**<br>`[{"id":1,"name":"Классика","description":"Классическая литература"},{"id":2,"name":"Антиутопия","description":"Произведения о тоталитарном будущем"}]` | **500 Internal Server Error**<br>`{"title":"Internal Server Error","status":500,"detail":"Ошибка при работе с базой данных","instance":"/api/genres","traceId":"..."}` |
| GenresController | **GET** /api/genres/{id}<br>(жанр по ID) | **200 OK**<br>`{"id":4,"name":"Детектив","description":"Расследования и загадки"}` | **404 Not Found**<br>`{"title":"Not Found","status":404,"detail":"Жанр с ID 999 не найден.","instance":"/api/genres/999","traceId":"..."}` |
| GenresController | **POST** /api/genres<br>(создать жанр) | **201 Created** (+ `Location: /api/genres/6`)<br>`{"id":6,"name":"Поэзия","description":"Стихи и поэмы"}` | **409 Conflict**<br>`{"title":"Conflict","status":409,"detail":"Жанр 'Классика' уже существует.","instance":"/api/genres","traceId":"..."}`<br>(пустое имя → **400** с `errors.Name`) |
| GenresController | **PUT** /api/genres/{id}<br>(обновить жанр) | **204 No Content**<br>тело пустое | **404 Not Found**<br>`{"title":"Not Found","status":404,"detail":"Жанр с ID 999 не найден.","instance":"/api/genres/999","traceId":"..."}` |
| GenresController | **DELETE** /api/genres/{id}<br>(удалить жанр) | **204 No Content**<br>тело пустое | **409 Conflict**<br>`{"title":"Conflict","status":409,"detail":"Нельзя удалить жанр: в нём есть книги.","instance":"/api/genres/1","traceId":"..."}` |

## BooksController

| контроллер | endpoint | корректный ответ | ответ об ошибке |
|---|---|---|---|
| BooksController | **GET** /api/books<br>(список книг) | **200 OK**<br>`[{"id":1,"title":"Преступление и наказание","publishedYear":1866,"pageCount":672,"authorId":1,"authorName":"Фёдор Достоевский","genreId":1,"genreName":"Классика"},{"id":3,"title":"1984","publishedYear":1949,"pageCount":328,"authorId":3,"authorName":"Джордж Оруэлл","genreId":2,"genreName":"Антиутопия"}]` | **500 Internal Server Error**<br>`{"title":"Internal Server Error","status":500,"detail":"Ошибка при работе с базой данных","instance":"/api/books","traceId":"..."}` |
| BooksController | **GET** /api/books/{id}<br>(книга по ID) | **200 OK**<br>`{"id":2,"title":"Мастер и Маргарита","publishedYear":1967,"pageCount":480,"authorId":2,"authorName":"Михаил Булгаков","genreId":5,"genreName":"Мистика"}` | **404 Not Found**<br>`{"title":"Not Found","status":404,"detail":"Книга с ID 999 не найдена.","instance":"/api/books/999","traceId":"..."}` |
| BooksController | **POST** /api/books<br>(добавить книгу) | **201 Created** (+ `Location: /api/books/6`)<br>`{"id":6,"title":"Идиот","publishedYear":1869,"pageCount":640,"authorId":1,"authorName":"Фёдор Достоевский","genreId":1,"genreName":"Классика"}` | **400 Bad Request**<br>`{"title":"Bad Request","status":400,"detail":"Ошибки валидации","instance":"/api/books","traceId":"...","errors":{"Title":["Поле 'Title' обязательно для заполнения."],"PageCount":["Количество страниц должно быть от 1 до 100000."]}}`<br>(несуществующий автор/жанр → **400** с `errors.AuthorId` / `errors.GenreId`) |
| BooksController | **PUT** /api/books/{id}<br>(обновить книгу) | **204 No Content**<br>тело пустое | **404 Not Found**<br>`{"title":"Not Found","status":404,"detail":"Книга с ID 999 не найдена.","instance":"/api/books/999","traceId":"..."}` |
| BooksController | **DELETE** /api/books/{id}<br>(удалить книгу и её записи о прочтении) | **204 No Content**<br>тело пустое | **404 Not Found**<br>`{"title":"Not Found","status":404,"detail":"Книга с ID 999 не найдена.","instance":"/api/books/999","traceId":"..."}` |

## ReadingRecordsController

| контроллер | endpoint | корректный ответ | ответ об ошибке |
|---|---|---|---|
| ReadingRecordsController | **GET** /api/readingrecords<br>(все записи о прочтении) | **200 OK**<br>`[{"id":1,"bookId":1,"bookTitle":"Преступление и наказание","startDate":"2026-01-05T00:00:00","finishDate":"2026-01-28T00:00:00","rating":9,"review":"Тяжело, но очень сильно.","isFinished":true},{"id":5,"bookId":5,"bookTitle":"Собака Баскервилей","startDate":"2026-12-01T00:00:00","finishDate":null,"rating":null,"review":null,"isFinished":false}]` | **500 Internal Server Error**<br>`{"title":"Internal Server Error","status":500,"detail":"Ошибка при работе с базой данных","instance":"/api/readingrecords","traceId":"..."}` |
| ReadingRecordsController | **GET** /api/readingrecords/{id}<br>(запись по ID) | **200 OK**<br>`{"id":3,"bookId":3,"bookTitle":"1984","startDate":"2026-03-03T00:00:00","finishDate":"2026-03-12T00:00:00","rating":9,"review":"Пугающе актуально.","isFinished":true}` | **404 Not Found**<br>`{"title":"Not Found","status":404,"detail":"Запись о прочтении с ID 999 не найдена.","instance":"/api/readingrecords/999","traceId":"..."}` |
| ReadingRecordsController | **POST** /api/readingrecords<br>(добавить запись) | **201 Created** (+ `Location: /api/readingrecords/6`)<br>`{"id":6,"bookId":4,"bookTitle":"451 градус по Фаренгейту","startDate":"2026-12-10T00:00:00","finishDate":null,"rating":null,"review":null,"isFinished":false}` | **400 Bad Request**<br>`{"title":"Bad Request","status":400,"detail":"Ошибки валидации","instance":"/api/readingrecords","traceId":"...","errors":{"FinishDate":["Дата окончания не может быть раньше даты начала."]}}`<br>(оценка вне 1–10 → **400** с `errors.Rating`) |
| ReadingRecordsController | **PUT** /api/readingrecords/{id}<br>(обновить запись) | **204 No Content**<br>тело пустое | **404 Not Found**<br>`{"title":"Not Found","status":404,"detail":"Запись о прочтении с ID 999 не найдена.","instance":"/api/readingrecords/999","traceId":"..."}` |
| ReadingRecordsController | **DELETE** /api/readingrecords/{id}<br>(удалить запись) | **204 No Content**<br>тело пустое | **404 Not Found**<br>`{"title":"Not Found","status":404,"detail":"Запись о прочтении с ID 999 не найдена.","instance":"/api/readingrecords/999","traceId":"..."}` |

> Перед сдачей прогоните запросы через Swagger/Postman и при необходимости замените примеры на реальные ответы (скриншоты можно приложить к отчёту).
