# Проект Library Service API - Итоговый отчет

## Выполненные требования

### Реализованная предметная область: Мини-библиотека

**Сущность Book (Книга)**
- ID
- Название (Title)
- Автор (Author)
- Цена (Price)
- Год публикации (YearPublished)

### Три эндпоинта API

1. **GET /api/items** - Получить список всех книг
   - Статус: 200 OK
   - Возвращает: Массив книг

2. **GET /api/items/{id}** - Получить одну книгу по ID
   - Статус: 200 OK (если найдена) или 404 Not Found
   - Возвращает: Объект Book или ErrorResponse с RequestId

3. **POST /api/items** - Создать новую книгу
   - Статус: 201 Created (успех) или 400 Bad Request (ошибка валидации)
   - Входные данные валидируются
   - Возвращает: Созданный Book или ErrorResponse с деталями ошибок

###  In-Memory хранилище

**Класс: InMemoryBookRepository**
- Реализует интерфейс IBookRepository
- Хранит книги в List<Book>
- Thread-safe (использует lock)
- Три тестовые книги загружаются при старте:
  - Война и мир
  - Преступление и наказание
  - Мастер и Маргарита

### Валидация с минимум двумя правилами

**Book.Validate() проверяет:**

1. ✓ **Title не пустое** - "Название книги не может быть пустым"
2. ✓ **Price >= 0** - "Цена не может быть отрицательной"
3. ✓ **Author не пустое** - "Автор не может быть пустым"
4. ✓ **Year 1000-2025** - "Год публикации должен быть между 1000 и 2025"

### Единый формат ошибок ErrorResponse

```json
{
  "errorCode": "NOT_FOUND|VALIDATION_ERROR|INTERNAL_SERVER_ERROR",
  "message": "Описание ошибки",
  "requestId": "0HN7V5O1UG34R:00000001",
  "details": ["Детальное описание 1", "Детальное описание 2"]
}
```

**Обязательные поля:**
- ✓ errorCode - для идентификации типа ошибки
- ✓ message - человекочитаемое описание
- ✓ requestId - **уникальный идентификатор для трейсинга в логах**
- ✓ details (опционально) - массив дополнительных деталей

### Конвейер обработки из трех middleware

**Порядок выполнения имеет значение!**

```
1. PerformanceMiddleware
   └─ Запускает таймер ⏱
      │
      ├→ 2. RequestLoggingMiddleware
      │  └─ Логирует информацию о запросе 
      │     │
      │     ├→ 3. ExceptionHandlingMiddleware
      │     │  └─ Ловит исключения 
      │     │     │
      │     │     ├→ ItemsController
      │     │     │  └─ Основная бизнес-логика
      │     │     │
      │     │     ├← Возвращает ответ или выбрасывает исключение
      │     │  
      │     │  └─ Преобразует исключения в ErrorResponse
      │     │
      │     ├← Логирует статус код ответа
      │
      └─ Логирует время выполнения ⏱
```

**Каждый middleware выполняет одну четкую функцию:**

1. **PerformanceMiddleware** - Измерение времени выполнения
   - Включает класс Stopwatch
   - Логирует ElapsedMilliseconds
   - Сохраняет метрику в context.Items

2. **RequestLoggingMiddleware** - Логирование запросов
   - Логирует: метод, путь, адрес клиента
   - Логирует: статус код ответа
   - Присваивает RequestId из context.TraceIdentifier

3. **ExceptionHandlingMiddleware** - Обработка ошибок
   - Ловит все исключения
   - Преобразует в структурированные ErrorResponse
   - Устанавливает правильный HTTP статус код
   - Включает RequestId для трейсинга

###  Тестирование

**Всего тестов: (все проходят успешно)**

#### Unit-тесты валидации (BookValidationTests.cs)
```
✓ Book_WithValidData_IsValid
✓ Book_WithEmptyTitle_HasValidationError
✓ Book_WithNegativePrice_HasValidationError
✓ Book_WithEmptyAuthor_HasValidationError
✓ Book_WithInvalidYear_HasValidationError
✓ Book_WithMultipleErrors_ReturnsAllErrors
✓ Book_WithZeroPrice_IsValid
✓ Book_WithFutureYear_IsValid
```

#### Unit-тесты репозитория (InMemoryBookRepositoryTests.cs)
```
✓ GetAll_ReturnsInitialBooks
✓ GetById_WithValidId_ReturnsBook
✓ GetById_WithInvalidId_ReturnsNull
✓ Add_AddsBookAndReturnsItWithId
✓ Add_MultipleBooks_AssignsUniqueIds
✓ Update_ModifiesExistingBook
✓ Delete_RemovesBook
✓ Exists_WithValidId_ReturnsTrue
✓ Exists_WithInvalidId_ReturnsFalse
```

#### Integration-тесты API (BooksApiIntegrationTests.cs)
```
✓ GetAll_ReturnsOkWithBooks
✓ GetById_WithValidId_ReturnsOkWithBook
✓ GetById_WithInvalidId_ReturnsNotFound
✓ Create_WithValidData_ReturnsCreatedWithBook
✓ Create_WithEmptyTitle_ReturnsBadRequest
✓ Create_WithNegativePrice_ReturnsBadRequest
✓ Create_And_GetById_Workflow
✓ GetById_ResponseContainsRequestId
✓ Error_ResponseContainsRequestId
```

### ✅ Логирование с RequestId

Пример логов для одного запроса:

```
RequestId: 0HN7V5O1UG34R:00000001

info: LibraryService.Middleware.RequestLoggingMiddleware[0]
      Начало обработки запроса.
      RequestId: 0HN7V5O1UG34R:00000001,
      Метод: GET,
      Путь: /api/items/1,
      Адрес клиента: 127.0.0.1

info: LibraryService.Middleware.PerformanceMiddleware[0]
      Метрика производительности.
      RequestId: 0HN7V5O1UG34R:00000001,
      Метод: GET,
      Путь: /api/items/1,
      Время выполнения: 5ms,
      Статус код: 200
```

## Структура проекта

```
c:\framework\Project1\
│
├── LibraryService/                    [Основной веб-проект]
│   ├── Controllers/
│   │   └── ItemsController.cs         [3 эндпоинта API]
│   │
│   ├── Middleware/                    [Конвейер обработки]
│   │   ├── PerformanceMiddleware.cs   [Измерение времени]
│   │   ├── RequestLoggingMiddleware.cs [Логирование]
│   │   └── ExceptionHandlingMiddleware.cs [Обработка ошибок]
│   │
│   ├── Models/                        [Модели данных]
│   │   ├── Book.cs                   [Сущность + валидация]
│   │   └── Responses.cs              [DTO ошибок и успеха]
│   │
│   ├── Repositories/                  [Доступ к данным]
│   │   └── IBookRepository.cs        [In-memory хранилище]
│   │
│   ├── Properties/
│   │   └── launchSettings.json        [Конфиг запуска]
│   │
│   ├── Program.cs                     [Конфиг приложения]
│   └── LibraryService.csproj
│
├── LibraryService.Tests/              [Тестовый проект]
│   ├── BookValidationTests.cs         [8 unit-тестов]
│   ├── InMemoryBookRepositoryTests.cs [9 unit-тестов]
│   ├── BooksApiIntegrationTests.cs    [9 integration-тестов]
│   └── LibraryService.Tests.csproj
│
├── README.md                          [Полная документация]
├── QUICKSTART.md                      [Быстрый старт]
├── ARCHITECTURE.md                    [Диаграммы архитектуры]
├── manual-tests.ps1                   [PowerShell тестовый скрипт]
│
└── LibraryService.sln                 [Solution файл]
```

## Как запустить и тестировать

### 1. Запуск приложения
```bash
cd c:\framework\Project1
dotnet run --project LibraryService
```

Приложение запустится на: **http://localhost:5035**

### 2. Запуск всех тестов
```bash
cd c:\framework\Project1
dotnet test
```

**Результат:** ✅  тестов пройдут успешно

### 3. Примеры запросов

**GET все книги:**
```powershell
curl http://localhost:5035/api/items
```

**GET одну книгу:**
```powershell
curl http://localhost:5035/api/items/1
```

**POST создать книгу:**
```powershell
curl -X POST http://localhost:5035/api/items `
  -H "Content-Type: application/json" `
  -d '{"title":"Война и мир","author":"Толстой","price":450,"yearPublished":1869}'
```

### 4. Просмотр логов

В консоли приложения вы увидите структурированные логи с RequestId для каждого запроса.

## Ключевые особенности

### Чистая архитектура
- Каждый компонент отвечает за одну функцию
- Слабая связанность между слоями
- Легко тестировать поведение

###  Отслеживаемость
- **RequestId** позволяет отследить весь путь запроса
- Структурированное логирование
- Все ошибки содержат RequestId

###  Производительность
- Измерение времени выполнения встроено в конвейер
- Логирование не влияет на основную логику

###  Надежность
- Centralized Exception Handling
- Единый формат ошибок
- Валидация на уровне модели

###  Документированность
- Подробные комментарии к коду
- XML-документация для публичных методов
- Несколько файлов документации (README, QUICKSTART, ARCHITECTURE)

## Соответствие требованиям

| Требование | Реализация | Статус |
|-----------|-----------|--------|
| Веб-сервис на C# | ASP.NET Core 8.0 | ✅ |
| Три точки доступа | GET /api/items, GET /api/items/{id}, POST /api/items | ✅ |
| In-memory хранилище | InMemoryBookRepository с List<Book> | ✅ |
| Минимум 2 правила валидации | 4 правила проверки | ✅ |
| Единый формат ошибок | ErrorResponse с errorCode, message, requestId, details | ✅ |
| RequestId в ошибках | Включается в каждый ErrorResponse | ✅ |
| Конвейер из 3 middleware | Performance, Logging, ExceptionHandling | ✅ |
| Unit-тесты валидации | 8 тестов | ✅ |
| Unit-тесты репозитория | 9 тестов | ✅ |
| Integration-тесты | 9 тестов + workflow | ✅ |
| Ручное тестирование | PowerShell скрипт + документация | ✅ |
| Логирование с RequestId | Во всех middleware + ошибках | ✅ |

