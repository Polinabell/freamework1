# Library Service API

Веб-сервис мини-библиотеки, демонстрирующий архитектуру обработки HTTP-запросов через конвейерную обработку.

## Архитектура

### Компоненты:
- **Модели предметной области** (`Book.cs`) - сущность с правилами валидации
- **Репозиторий** (`IBookRepository`) - in-memory хранилище данных
- **API контроллер** (`ItemsController`) - три эндпоинта для работы с книгами
- **Конвейер обработки**:
  - `PerformanceMiddleware` - измерение времени выполнения
  - `RequestLoggingMiddleware` - логирование запросов и ответов
  - `ExceptionHandlingMiddleware` - преобразование исключений в структурированные ответы об ошибках

## Требования валидации

Книга считается валидной, если:
1. Название (Title) - не пустое
2. Цена (Price) - неотрицательное число
3. Автор (Author) - не пустое
4. Год публикации (YearPublished) - от 1000 до текущего года + 1

## API Endpoints

### GET /api/items
Получить список всех книг в библиотеке.

**Запрос (PowerShell):**
```powershell
Invoke-WebRequest -Uri "http://localhost:5035/api/items" -Method GET -UseBasicParsing
```


**Ответ (200 OK):**
```json
[
  {
    "id": 1,
    "title": "Война и мир",
    "author": "Лев Толстой",
    "price": 450,
    "yearPublished": 1869
  },
  {
    "id": 2,
    "title": "Преступление и наказание",
    "author": "Федор Достоевский",
    "price": 380,
    "yearPublished": 1866
  }
]
```

### GET /api/items/{id}
Получить одну книгу по ID.

**Запрос (PowerShell):**
```powershell
Invoke-WebRequest -Uri "http://localhost:5035/api/items/1" -Method GET -UseBasicParsing
```

**Ответ (200 OK):**
```json
{
  "id": 1,
  "title": "Война и мир",
  "author": "Лев Толстой",
  "price": 450,
  "yearPublished": 1869
}
```

**Ответ при ошибке (404 Not Found):**
```json
{
  "errorCode": "NOT_FOUND",
  "message": "Книга с ID 999 не найдена",
  "requestId": "0HN7V5O1UG34R:00000001"
}
```

### POST /api/items
Создать новую книгу.

**Запрос (PowerShell):**
```powershell
# Шаг 1: Создайте переменную с данными книги
$book = @{
    title = "Мастер и Маргарита"
    author = "Михаил Булгаков"
    price = 400
    year = 1966
} | ConvertTo-Json

# Шаг 2: Отправьте запрос
Invoke-WebRequest -Uri "http://localhost:5035/api/items" -Method POST -ContentType "application/json" -Body $book -UseBasicParsing
```

**Запрос (curl):**
```bash
curl -X POST "http://localhost:5035/api/items" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Мастер и Маргарита",
    "author": "Михаил Булгаков",
    "price": 400,
    "yearPublished": 1966
  }'
```

**Ответ (201 Created):**
```json
{
  "id": 4,
  "title": "Мастер и Маргарита",
  "author": "Михаил Булгаков",
  "price": 400,
  "yearPublished": 1966
}
```

**Ответ при ошибке валидации (400 Bad Request):**
```json
{
  "errorCode": "VALIDATION_FAILED",
  "message": "Данные книги не прошли валидацию",
  "requestId": "0HN7V5O1UG34R:00000002",
  "details": "Название книги обязательно; Цена должна быть больше 0"
}
```

**Примечание для PowerShell:** При ошибке 400 PowerShell выбросит исключение. Чтобы увидеть детали ошибки, используйте try-catch:
```powershell
try {
    $response = Invoke-WebRequest -Uri "http://localhost:5035/api/items" -Method POST -ContentType "application/json" -Body $book -UseBasicParsing
} catch {
    $_.Exception.Response.GetResponseStream() | ForEach-Object {
        $reader = New-Object System.IO.StreamReader($_)
        $reader.ReadToEnd() | ConvertFrom-Json
    }
}
```

### DELETE /api/items/{id}
Удалить книгу по ID.

**Запрос (PowerShell):**
```powershell
Invoke-WebRequest -Uri "http://localhost:5035/api/items/1" -Method DELETE -UseBasicParsing
```

**Запрос (curl):**
```bash
curl -X DELETE "http://localhost:5035/api/items/1"
```

**Ответ (204 No Content):** Тело ответа пусто, книга удалена успешно.

## Запуск приложения

### Из источника

```bash
# Клонировать репозиторий
cd c:\framework\Project1

# Запустить веб-сервис
dotnet run --project LibraryService

# Приложение запустится на http://localhost:5035
```

### Swagger UI

Когда приложение запущено в режиме Development, вы можете открыть Swagger UI:
```
http://localhost:5035/swagger/index.html
```

## Запуск тестов

**Всего: 9 тестов** (6 integration + 3 unit)

### Список тестов:
-  `GetAll_ReturnsOkWithBooks` - получение всех книг
-  `GetById_WithValidId_ReturnsOkWithBook` - получение книги по ID
-  `GetById_WithInvalidId_ReturnsNotFound` - обработка 404 при неверном ID
-  `Create_WithValidData_ReturnsCreatedWithBook` - создание книги с корректными данными
-  `Create_WithEmptyTitle_ReturnsBadRequest` - валидация: пусто название
-  `Create_WithNegativePrice_ReturnsBadRequest` - валидация: отрицательная цена
-  `Create_And_GetById_Workflow` - тест workflow: создание и получение
-  `GetById_ResponseContainsRequestId` - проверка RequestId в ответе
-  `Error_ResponseContainsRequestId` - проверка RequestId в ошибке

### Unit-тесты (валидация и репозиторий)
```bash
cd c:\framework\Project1
dotnet test LibraryService.Tests --filter BookValidationTests
dotnet test LibraryService.Tests --filter InMemoryBookRepositoryTests
```

### Integration-тесты (API endpoints)
```bash
cd c:\framework\Project1
dotnet test LibraryService.Tests --filter BooksApiIntegrationTests
```

### Все тесты
```bash
cd c:\framework\Project1
dotnet test
```

## Логирование

Как логирование, так и метрики производительности записываются в консоль в формате:

```
info: LibraryService.Middleware.RequestLoggingMiddleware[0]
      Начало обработки запроса. RequestId: 0HN7V5O1UG34R:00000001, Метод: GET, Путь: /api/items/1, Адрес клиента: ::1

info: LibraryService.Middleware.PerformanceMiddleware[0]
      Метрика производительности. RequestId: 0HN7V5O1UG34R:00000001, Метод: GET, Путь: /api/items/1, Время выполнения: 5ms, Статус код: 200
```

Каждый запрос имеет уникальный `RequestId`, который:
- Присутствует в ответе об ошибке
- Используется для отслеживания запроса в логах
- Помогает при диагностике проблем

## Сценарии тестирования

### Сценарий 1: Создание и получение книги

**PowerShell:**
```powershell
# Шаг 1: Создать переменную с данными книги
$book = @{
    title = "Война и мир"
    author = "Лев Толстой"
    price = 450
    year = 1869
} | ConvertTo-Json

# Шаг 2: Отправить POST запрос и сохранить ответ
$response = Invoke-WebRequest -Uri "http://localhost:5035/api/items" -Method POST -ContentType "application/json" -Body $book -UseBasicParsing
$createdBook = $response.Content | ConvertFrom-Json

# Шаг 3: Получить созданную книгу по ID
Invoke-WebRequest -Uri "http://localhost:5035/api/items/$($createdBook.id)" -Method GET -UseBasicParsing
```

**curl (Linux/macOS):**
```bash
# 1. Создать новую книгу
curl -X POST "http://localhost:5035/api/items" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Война и мир",
    "author": "Лев Толстой",
    "price": 450,
    "year": 1869
  }'

# В ответе вернется ID (например, 4)
# 2. Получить созданную книгу по ID
curl -X GET "http://localhost:5035/api/items/4"
```

### Сценарий 2: Обработка ошибки валидации

**PowerShell:**
```powershell
# Шаг 1: Создать переменную с неправильными данными (пустой title)
$invalidBook = @{
    title = ""
    author = "Автор"
    price = 100
    year = 2024
} | ConvertTo-Json

# Шаг 2: Отправить запрос
Invoke-WebRequest -Uri "http://localhost:5035/api/items" -Method POST -ContentType "application/json" -Body $invalidBook -UseBasicParsing
# Ответ содержит детальную информацию об ошибках валидации
```

**curl:**
```bash
# Попытка создать книгу без названия
curl -X POST "http://localhost:5035/api/items" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "",
    "author": "Автор",
    "price": 100,
    "year": 2024
  }'

# Ответ содержит детальную информацию об ошибках валидации
```

### Сценарий 3: Обработка 404 ошибки

**PowerShell:**
```powershell
# Попытка получить несуществующую книгу
Invoke-WebRequest -Uri "http://localhost:5035/api/items/999" -Method GET -UseBasicParsing
# Ответ содержит структурированную ошибку с RequestId
```

**curl:**
```bash
# Попытка получить несуществующую книгу
curl -X GET "http://localhost:5035/api/items/999"
# Ответ содержит структурированную ошибку с RequestId
```

## Структура проекта

```
LibraryService/
├── Controllers/
│   └── ItemsController.cs           # API endpoints
├── Middleware/
│   ├── RequestLoggingMiddleware.cs   # Логирование запросов
│   ├── ExceptionHandlingMiddleware.cs # Обработка исключений
│   └── PerformanceMiddleware.cs      # Метрики производительности
├── Models/
│   ├── Book.cs                       # Модель и валидация
│   └── Responses.cs                  # DTO ответов
├── Repositories/
│   └── IBookRepository.cs            # In-memory хранилище
└── Program.cs                         # Конфигурация приложения

LibraryService.Tests/
├── BookValidationTests.cs            # Unit-тесты валидации
├── InMemoryBookRepositoryTests.cs   # Unit-тесты репозитория
└── BooksApiIntegrationTests.cs      # Integration tests
```

## Техн

ологии

- **.NET 8.0** - платформа
- **ASP.NET Core** - веб-фреймворк
- **xUnit** - фреймворк для тестирования
- **System.Text.Json** - сериализация JSON

## Описание конвейера обработки

Запрос проходит через следующие слои (в порядке выполнения):

1. **PerformanceMiddleware**
   - Запускает таймер
   - Пропускает запрос дальше
   - Логирует время выполнения

2. **RequestLoggingMiddleware**
   - Логирует метод, путь, источник запроса
   - Логирует статус код ответа

3. **ExceptionHandlingMiddleware**
   - Ловит любые исключения
   - Преобразует их в структурированные ErrorResponse
   - Преобразует специфичные исключения в соответствующие HTTP статус коды

4. **Выполнение контроллера**
   - ItemsController обрабатывает запрос
   - Выполняется бизнес-логика
   - Возвращается ответ или выбрасывается исключение

Порядок middleware важен! Если бы ExceptionHandlingMiddleware был первым, то PerformanceMiddleware не поймал бы информацию о выполнении при возникновении исключения.
