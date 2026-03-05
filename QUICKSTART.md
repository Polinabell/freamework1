# Быстрый старт

## Запуск приложения

### 1. Откройте терминал в корневой папке проекта
```bash
cd c:\framework\Project1
```

### 2. Запустите веб-сервис
```bash
dotnet run --project LibraryService
```

### 3. Дождитесь появления сообщения
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5035
```

Приложение запустится и будет готово к приему запросов.

## Быстрое тестирование в PowerShell

Откройте еще один терминал и выполняйте команды:

### Получить все книги
```powershell
Invoke-WebRequest -Uri "http://localhost:5035/api/items" -Method GET
```

### Получить книгу по ID
```powershell
Invoke-WebRequest -Uri "http://localhost:5035/api/items/1" -Method GET | ConvertFrom-Json
```

### Создать новую книгу
```powershell
$book = @{
    title = "Мастер и Маргарита"
    author = "Михаил Булгаков"
    price = 400
    yearPublished = 1966
} | ConvertTo-Json

Invoke-WebRequest -Uri "http://localhost:5035/api/items" `
    -Method POST `
    -ContentType "application/json" `
    -Body $book
```

### Запустить тесты validation
```powershell
dotnet test LibraryService.Tests
```

## Запуск полного набора тестов

```bash
cd c:\framework\Project1
dotnet test
```

**Результат:** 26 тестов должны пройти успешно

## Просмотр логов

Когда вы выполняете запросы, в окне с запущенным приложением вы увидите логи:

```
info: LibraryService.Middleware.RequestLoggingMiddleware[0]
      Начало обработки запроса. RequestId: 0HN..., Метод: GET, Путь: /api/items/1

info: LibraryService.Middleware.PerformanceMiddleware[0]
      Метрика производительности. RequestId: 0HN..., Время выполнения: 5ms, Статус код: 200
```

Каждый логомhttps://github.com имеет уникальный `RequestId`, который помогает отследить весь путь от запроса в логах.

## Swagger документация

Когда приложение запущено, откройте в браузере:
```
http://localhost:5035/swagger/index.html
```

Там вы сможете:
- Увидеть все доступные endpoint'ы
- Просмотреть структуру запросов и ответов
- Отправлять тестовые запросы прямо из браузера

## Примеры ошибок

### Книга не найдена (404)
```powershell
Invoke-WebRequest -Uri "http://localhost:5035/api/items/999" -Method GET
```

**Ответ:**
```json
{
  "errorCode": "NOT_FOUND",
  "message": "Книга с ID 999 не найдена",
  "requestId": "0HN7V5O1UG34R:00000001"
}
```

### Ошибка валидации (400)
```powershell
$invalidBook = @{
    title = ""
    author = "Автор"
    price = -100
    yearPublished = 3000
} | ConvertTo-Json

Invoke-WebRequest -Uri "http://localhost:5035/api/items" `
    -Method POST `
    -ContentType "application/json" `
    -Body $invalidBook
```

**Ответ:**
```json
{
  "errorCode": "VALIDATION_ERROR",
  "message": "Ошибка валидации данных",
  "requestId": "0HN7V5O1UG34R:00000002",
  "details": [
    "Название книги не может быть пустым",
    "Цена не может быть отрицательной",
    "Год публикации должен быть между 1000 и 2027"
  ]
}
```

## Остановка приложения

В окне терминала с приложением нажмите:
```
Ctrl + C
```

## Структура проекта

```
c:\framework\Project1\
├── LibraryService/              # Основной проект API
│   ├── Controllers/             # REST endpoints
│   ├── Middleware/              # Конвейер обработки запросов
│   ├── Models/                  # Модели данных и DTO
│   ├── Repositories/            # Хранилище данных (in-memory)
│   └── Program.cs               # Конфигурация приложения
│
├── LibraryService.Tests/        # Тестовые проекты
│   ├── BookValidationTests.cs       # Unit-тесты валидации
│   ├── InMemoryBookRepositoryTests.cs  # Unit-тесты репозитория
│   └── BooksApiIntegrationTests.cs  # Integration-тесты API
│
├── README.md                    # Подробная документация
├── QUICKSTART.md               # Этот файл
└── manual-tests.ps1            # Автоматизированный тестовый скрипт
```

## Типичный рабочий сценарий

1. **Разработка**: Запустить API `dotnet run`
2. **Тестирование**: Выполнить unit-тесты `dotnet test`
3. **Отладка**: Просмотреть логи в консоли приложения
4. **Отладка проблем**: Искать `RequestId` в логах для отслеживания полного пути запроса

## Поиск проблем по RequestId

Если тест или запрос не прошел:
1. Найдите `RequestId` в ответе об ошибке
2. Откройте консоль приложения
3. Поиск по `RequestId` покажет весь путь запроса:
   - Когда запрос пришел
   - Сколько времени выполнялся
   - Какой статус код был возвращен

Это помогает быстро понять, что произошло с конкретным запросом!
