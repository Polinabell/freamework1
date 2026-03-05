# Library Service - Диаграмма архитектуры

## Конвейер обработки HTTP-запроса

```
HTTP-запрос
     │
     ▼
┌─────────────────────────────────────────────────────────┐
│     PerformanceMiddleware (Слой 1)                      │
│  • Запускает таймер                                     │
│  • Пропускает запрос дальше                             │
│  • Логирует время выполнения и статус код               │
└─────────────────────────────────────────────────────────┘
     │
     ▼
┌─────────────────────────────────────────────────────────┐
│     RequestLoggingMiddleware (Слой 2)                   │
│  • Логирует метод, путь, адрес клиента                 │
│  • Логирует статус код ответа                          │
│  • Присваивает RequestId для трейсинга                  │
└─────────────────────────────────────────────────────────┘
     │
     ▼
┌─────────────────────────────────────────────────────────┐
│     ExceptionHandlingMiddleware (Слой 3)                │
│  • Ловит все исключения                                 │
│  • Преобразует в структурированные ErrorResponse        │
│  • Возвращает правильный HTTP статус код               │
└─────────────────────────────────────────────────────────┘
     │
     ▼
┌─────────────────────────────────────────────────────────┐
│     ItemsController                                     │
│  • GetAll()        - GET /api/items                     │
│  • GetById()       - GET /api/items/{id}                │
│  • Create()        - POST /api/items                    │
└─────────────────────────────────────────────────────────┘
     │
     ▼
┌─────────────────────────────────────────────────────────┐
│     Валидация (Book.Validate())                         │
│  • Проверка title не пустое                             │
│  • Проверка price >= 0                                  │
│  • Проверка author не пустое                            │
│  • Проверка year 1000-2025                              │
└─────────────────────────────────────────────────────────┘
     │
     ▼
┌─────────────────────────────────────────────────────────┐
│     IBookRepository (InMemoryBookRepository)            │
│  • Хранилище книг в памяти процесса                     │
│  • Методы: GetAll(), GetById(), Add(), Update(), Delete()│
└─────────────────────────────────────────────────────────┘
     │
     ▼
   HTTP-ответ с RequestId в ошибках
```

## Формат ответа об ошибке

```json
{
  "errorCode": "VALIDATION_ERROR|NOT_FOUND|INTERNAL_SERVER_ERROR",
  "message": "Человекочитаемое описание ошибки",
  "requestId": "0HN7V5O1UG34R:00000001",
  "details": ["Детали ошибки 1", "Детали ошибки 2"]
}
```

## Поток данных при создании книги

```
POST /api/items
{
  "title": "Война и мир",
  "author": "Лев Толстой",
  "price": 450,
  "yearPublished": 1869
}
     │
     ▼
  Create() в ItemsController
     │
     ▼
  Book.Validate()
     │
     ├─ Проверка title... ✓
     ├─ Проверка price... ✓
     ├─ Проверка author... ✓
     ├─ Проверка year... ✓
     │
     ▼
  IBookRepository.Add(book)
     │
     ▼
  Возврат созданной книги с новым ID
     │
     ▼
201 Created
{
  "id": 4,
  "title": "Война и мир",
  "author": "Лев Толстой",
  "price": 450,
  "yearPublished": 1869
}
```

## Логирование RequestId

`RequestId` сгенерируется для каждого запроса и при ошибке включается в ответ.

Beispiel логов для одного запроса:

```
[00:00:01.234] RequestId: 0HN7V5O1UG34R:00000001
info: LibraryService.Middleware. RequestLoggingMiddleware[0]
      Начало обработки запроса. 
      RequestId: 0HN7V5O1UG34R:00000001,
      Метод: POST,
      Путь: /api/items,
      Адрес клиента: 127.0.0.1

info: LibraryService.Middleware.PerformanceMiddleware[0]
      Метрика производительности.
      RequestId: 0HN7V5O1UG34R:00000001,
      Метод: POST,
      Путь: /api/items,
      Время выполнения: 12ms,
      Статус код: 201

info: LibraryService.Controllers.ItemsController[0]
      Книга создана:
      Id=4, Title="Война и мир", Author="Лев Толстой", Price=450, YearPublished=1869
```

При поиске проблем достаточно найти нужный `RequestId` в логах!

## Компоненты и их ответственность

### Controllers/ItemsController.cs
- Обработка HTTP запросов
- Валидация входных данных
- Возврат правильных HTTP статус кодов (200, 201, 400, 404)

### Models/Book.cs
- Регулярные выражения и бизнес-правила валидации
- Метод `Validate()` возвращает список ошибок

### Repositories/IBookRepository.cs
- Абстракция доступа к данным
- InMemoryBookRepository - реализация с хранилищем в памяти
- Thread-safe благодаря использованию `lock`

### Middleware/\*.cs
- PerformanceMiddleware - измерение времени
- RequestLoggingMiddleware - логирование запросов/ответов
- ExceptionHandlingMiddleware - централизованная обработка ошибок

### Models/Responses.cs
- ErrorResponse - единый формат ошибок
- SuccessResponse - единый формат успешных ответов (при необходимости)

## Тестирование

### Unit-тесты (BookValidationTests.cs, InMemoryBookRepositoryTests.cs)
- Проверка правил валидации
- Проверка методов репозитория
- Не требует запущенного сервера

### Integration-тесты (BooksApiIntegrationTests.cs)
- Проверка HTTP endpoints
- Проверка полного конвейера обработки
- Проверка форма ответов об ошибках
- Требует WebApplicationFactory


