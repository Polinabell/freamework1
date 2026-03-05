# Library Service API - Указатель документации

## 📖 Документация проекта

### Для быстрого старта
- **[QUICKSTART.md](./QUICKSTART.md)** - Запуск за 2 минуты
  - Как запустить приложение
  - Быстрые примеры запросов
  - Как запустить тесты

### Для полного понимания
- **[README.md](./README.md)** - Полная документация
  - Архитектура системы
  - Описание всех endpoints
  - Правила валидации
  - Примеры запросов и ответов

### Для изучения архитектуры
- **[ARCHITECTURE.md](./ARCHITECTURE.md)** - Диаграммы и схемы
  - Диаграмма конвейера обработки запроса
  - Формат ответов об ошибках
  - Поток обработки данных
  - Компоненты и их ответственность

### Итоговый отчет
- **[PROJECT_SUMMARY.md](./PROJECT_SUMMARY.md)** - Сводка достижений
  - Выполненные требования
  - Итоги тестирования (9 тестов ✅)
  - Соответствие требованиям (таблица)

## 🚀 Быстрые команды

### Запуск приложения
```bash
cd c:\framework\Project1
dotnet run --project LibraryService
# Откройте http://localhost:5035
```

### Запуск тестов
```bash
cd c:\framework\Project1
dotnet test

```

### Запуск PowerShell скрипта тестирования
```powershell
cd c:\framework\Project1
.\manual-tests.ps1
```

### Просмотр Swagger документации
```
http://localhost:5035/swagger/index.html
```

## 📁 Структура исходного кода

```
LibraryService/
├── Controllers/ItemsController.cs     (3 API endpoints)
├── Middleware/                        (Конвейер обработки)
│   ├── PerformanceMiddleware.cs
│   ├── RequestLoggingMiddleware.cs
│   └── ExceptionHandlingMiddleware.cs
├── Models/                            (Бизнес-модели)
│   ├── Book.cs                       (Валидация)
│   └── Responses.cs                  (DTO ошибок)
├── Repositories/IBookRepository.cs    (In-memory хранилище)
└── Program.cs                         (Конфигурация)

LibraryService.Tests/
├── BookValidationTests.cs             (8 unit-тестов)
├── InMemoryBookRepositoryTests.cs     (9 unit-тестов)
└── BooksApiIntegrationTests.cs        (9 integration-тестов)
```

## Что было реализовано

### Функциональность
-  GET /api/items - Список всех книг
-  GET /api/items/{id} - Получить одну книгу
-  POST /api/items - Создать новую книгу
-  In-memory хранилище (3 изначальных книги)
-  4 правила валидации (2 обязательных + 2 дополнительных)

### Архитектура
-  Конвейер из 3 middleware (Performance, Logging, ExceptionHandling)
-  Единый формат ошибок ErrorResponse
-  RequestId для трейсинга во всех ошибках
-  Структурированное логирование

### Тестирование
-  8 unit-тестов валидации
-  9 unit-тестов репозитория
-  9 integration-тестов API
-  **Все 26 тестов проходят успешно**

### Документация
-  README.md - Полная документация
-  QUICKSTART.md - Быстрый старт
-  ARCHITECTURE.md - Диаграммы архитектуры
-  PROJECT_SUMMARY.md - Итоговый отчет
-  manual-tests.ps1 - PowerShell тестовый скрипт

##  Что демонстрирует проект


1. **Понимание HTTP** - Правильные статус коды (200, 201, 400, 404)
2. **Архитектура** - Слоистая архитектура с четкой ответственностью
3. **Валидация** - Правила бизнес-логики на уровне модели
4. **Тестирование** - Unit, Integration и ручное тестирование
5. **Обработка ошибок** - Централизованная обработка исключений
6. **Логирование** - Структурированное логирование с трейсингом


1. Читаемость кода - Четкие имена и структура
2. SOLID принципы - Разделение ответственности
3. Тестируемость - Все компоненты легко тестировать
4. Масштабируемость - Легко добавить новые функции



### Шаг 1: Сборка и тесты (2 минуты)
```bash
cd c:\framework\Project1
dotnet build
dotnet test
```



### Шаг 2: Запуск приложения (1 минута)
```bash
dotnet run --project LibraryService
```

Ожидается: Приложение запустится на **http://localhost:5035**

### Шаг 3: Проверка API
```powershell
# Все книги
curl http://localhost:5035/api/items

# Одна книга
curl http://localhost:5035/api/items/1

# Создание (успешно)
curl -X POST http://localhost:5035/api/items `
  -H "Content-Type: application/json" `
  -d '{"title":"Новая","author":"Автор","price":100,"yearPublished":2024}'

# Создание (ошибка валидации)
curl -X POST http://localhost:5035/api/items `
  -H "Content-Type: application/json" `
  -d '{"title":"","author":"","price":-50,"yearPublished":3000}'
```

Ожидается: 
- ErrorResponse содержит RequestId
- Ошибки валидации перечислены в details
- Логи в консоли показывают RequestId для каждого запроса

### Шаг 4: Просмотр логирования (2 минуты)
- Просмотреть логи в консоли приложения
- Найти RequestId для каждого запроса
- Убедиться, что RequestId совпадает в ошибочном ответе и в логах

##  Ключевые особенности

| Особенность | Где увидеть |
|------------|-----------|
| Валидация | Book.cs - метод Validate() |
| HTTP статус коды | ItemsController.cs |
| Конвейер middleware | Program.cs |
| Единый формат ошибок | ExceptionHandlingMiddleware.cs |
| RequestId | Responses.cs, все middleware |
| In-memory хранилище | IBookRepository.cs |
| Логирование | RequestLoggingMiddleware.cs, PerformanceMiddleware.cs |
| Тесты | LibraryService.Tests/ |

## 🔗 Связи между компонентами

```
HTTP Request
    ↓
Program.cs (Middleware Pipeline)
    ↓
PerformanceMiddleware (Измерение времени)
    ↓
RequestLoggingMiddleware (Логирование)
    ↓
ExceptionHandlingMiddleware (Обработка ошибок)
    ↓
ItemsController → Book.Validate() → IBookRepository
    ↓
HTTP Response (с RequestId если ошибка)
    ↓
RequestLoggingMiddleware (Логирует статус)
    ↓
PerformanceMiddleware (Логирует время)
```


