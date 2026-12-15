# CrossApp

Наскрізний проєкт з кросплатформного програмування.

**Предметна область:** склад.  
**Сутності:** Product (товар), StockBatch (партія), Warehouse (склад), Movement (переміщення).  
**Призначення:** облік залишків товарів по партіях.

## Структура проєкту

```text
CrossApp/
├── src/
│   ├── Api/
│   │   ├── Properties/
│   │   │   └── launchSettings.json
│   │   ├── Contracts/
│   │   │   └── SaveProductRequest.cs
│   │   ├── Endpoints/
│   │   │   └── ProductEndpoints.cs
│   │   ├── ApiExceptionHandler.cs
│   │   ├── Program.cs
│   │   ├── Api.http
│   │   ├── appsettings.json
│   │   └── Api.csproj
│   │
│   ├── Cli/
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json
│   │   ├── Program.cs
│   │   ├── Notifications/
│   │   │   ├── ConsoleSink.cs
│   │   │   └── FileSink.cs
│   │   └── Cli.csproj
│   │
│   ├── Core/
│   │   ├── Abstractions/
│   │   │   ├── INotificationSink.cs
│   │   │   ├── ICatalogStore.cs
│   │   │   ├── ICatalogImporter.cs
│   │   │   └── IStreamingCatalogImporter.cs
│   │   ├── Configuration/
│   │   │   └── AppOptions.cs
│   │   ├── Domain/
│   │   │   ├── Movement.cs
│   │   │   ├── Product.cs
│   │   │   ├── ProductTransferService.cs
│   │   │   └── Order.cs
│   │   ├── Dto/
│   │   │   ├── ProductDto.cs
│   │   │   ├── IImportItem.cs
│   │   │   ├── ImportResult.cs
│   │   │   └── WarehouseDto.cs
│   │   ├── Events/
│   │   │   ├── CatalogChangedEventArgs.cs
│   │   │   └── CatalogChangeKind.cs
│   │   ├── Import/
│   │   │   ├── ProductCsvImporter.cs
│   │   │   ├── ProductJsonImporter.cs
│   │   │   └── ProductDomainMapper.cs
│   │   ├── Reports/
│   │   │   ├── GroupSummary.cs
│   │   │   ├── MovementGroupLine.cs
│   │   │   ├── MovementLine.cs
│   │   │   ├── ReportExtensions.cs
│   │   │   ├── ReportService.cs
│   │   │   └── StockLine.cs
│   │   ├── Services/
│   │   │   └── CatalogService.cs
│   │   ├── Storage/
│   │   │   ├── InMemoryCatalogStore.cs
│   │   │   ├── FileCatalogStore.cs
│   │   │   ├── StoreFactory.cs
│   │   │   ├── CachingCatalogStore.cs
│   │   │   └── JsonCatalogImporter.cs
│   │   ├── EnvironmentInfo.cs
│   │   ├── DomainException.cs
│   │   ├── SampleData.cs
│   │   └── Core.csproj
│   ├── Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── AppDbContext.cs
│   │   │   ├── ProductRow.cs
│   │   │   └── BatchRow.cs
│   │   ├── Migrations/
│   │   ├── EfCatalogStore.cs
│   │   └── Infrastructure.csproj
│   ├── Web/
│   │   ├── Components/
│   │   │   └── Pages/
│   │   │       ├── Products.razor
│   │   │       └── ProductEdit.razor
│   │   ├── Contracts/
│   │   │   ├── ProductModel.cs
│   │   │   └── ApiResult.cs
│   │   ├── Services/
│   │   │   └── ProductsApiClient.cs
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   └── Web.csproj
│   └── tests/Core.Tests
│       ├── CatalogServiceTests.cs
│       ├── ReportServiceTests.cs
│       ├── ImportTests.cs
│       ├── TestData/
│       │   └── TestData.cs
│       └── Core.Tests.csproj
│
├── data/
│   ├── sample.csv
│   └── sample.json
├── CrossApp.sln
└── README.md
```

## Збірка

```bash
dotnet build
```

## Робота з каталогом товарів

Запуск із використанням сховища в пам'яті:

```bash
dotnet run --project src/Cli
```

Запуск із файловим сховищем:

```bash
dotnet run --project src/Cli -- --file
```

Запуск із кешуванням сховища в пам'яті:

```bash
dotnet run --project src/Cli -- --cache
```

Запуск із файловим сховищем та кешуванням:

```bash
dotnet run --project src/Cli -- --file --cache
```

Параметр `--file` вмикає збереження каталогу у JSON-файл. Параметр `--cache` додає декоратор кешування до вибраного сховища.

Програма демонструє додавання товару, прихід і видачу, пошук товарів за залишком, виведення каталогу та обробку помилок.

## Доменна модель

Клас `Product` представляє товар і контролює його стан. Поле залишку є приватним, а властивість `Quantity` доступна лише для читання.

Створення товару виконується через фабричний метод `Create()`, який перевіряє вхідні дані. Методи `RegisterArrival()` та `Issue()` змінюють залишок із перевіркою допустимих значень.

Методи `ToDto()` та `FromDto()` забезпечують перетворення між доменною сутністю та DTO.

### Інваріанти Product

### Інваріанти доменної моделі

**Product - товар**

| Інваріант | Реалізація |
|---|---|
| Ідентифікатор, SKU, назва й одиниця виміру не можуть бути порожніми | `Product.Create()` |
| Початковий залишок не може бути від'ємним | `Product.Create()` |
| Кількість приходу та видачі має бути більшою за нуль | `RegisterArrival()`, `Issue()` |
| Не можна видати більше товару, ніж є на залишку | `Issue()` |

**Переміщення товару**

| Інваріант | Реалізація |
|---|---|
| Джерело та призначення мають бути різними об'єктами | `ProductTransferService.Transfer()` |
| Переміщувати можна лише товари з однаковим SKU | `ProductTransferService.Transfer()` |
| Кількість переміщення має бути більшою за нуль | Перевіряється методом `Issue()` |
| Джерело повинно мати достатній залишок | Перевіряється методом `Issue()` |

**Order - замовлення**

| Інваріант | Реалізація |
|---|---|
| Ідентифікатор замовлення не може бути порожнім | `Order.Create()` |
| Нове замовлення створюється у стані `Draft` | Конструктор `Order` |
| Дозволені переходи: `Draft → Confirmed`, `Draft → Cancelled`, `Confirmed → Cancelled` | `Order.ChangeStatus()` |
| Недопустимі переходи станів заборонені | `Order.ChangeStatus()` |

Перевірки інваріантів виконуються до зміни стану відповідного об'єкта. Якщо умова порушена, генерується виняток, який повідомляє про причину помилки.

### Переміщення та стани замовлення

`ProductTransferService` виконує переміщення між різними позиціями одного товару з однаковим SKU, перевіряючи допустимість операції.

Клас `Order` демонструє керування станами замовлення: `Draft`, `Confirmed` і `Cancelled`. Дозволені переходи визначаються в методі зміни стану; недопустимі переходи викликають виняток.

## Імпорт даних

Програма підтримує CSV та JSON. Для результатів імпорту використовується `ImportResult<T>`, що містить успішно завантажені записи та список помилок.

`ProductDomainMapper` перетворює імпортовані DTO товарів на доменні об'єкти. Дані, що порушують доменні інваріанти, не створюються як доменні сутності.

## Інтерфейс ICatalogStore

`ICatalogStore` визначає спільний контракт для роботи з каталогом товарів. Він надає методи:

- `List()` - отримання списку товарів;
- `GetById(string id)` - пошук товару за ідентифікатором;
- `Add(Product item)` - додавання товару;
- `Update(Product item)` - оновлення товару;
- `Remove(string id)` - видалення товару.

Інтерфейс дозволяє використовувати різні реалізації сховища без зміни бізнес-логіки.

## Композиційний корінь

`Program.cs` виконує роль композиційного кореня застосунку: створює потрібне сховище, передає його сервісу та запускає сценарії роботи.

Сховище вибирається за аргументами командного рядка:

- без `--file` використовується `InMemoryCatalogStore`;
- з `--file` використовується `FileCatalogStore`;
- з `--cache` до вибраного сховища додається `CachingCatalogStore`.

Схема залежностей:

```text
Cli (Program.cs)
       |
       v
CatalogService
       |
       v
ICatalogStore
       |
       +---- InMemoryCatalogStore
       |
       +---- FileCatalogStore
       |
       +---- CachingCatalogStore
                    |
                    v
               ICatalogStore
```


## Доменні події

Для сповіщення про зміни каталогу товарів використовується подія `Changed` у класі `CatalogService`. Вона повідомляє про успішне додавання товару, прихід або видачу товару та інші реалізовані операції.

Для опису подій створено перелік `CatalogChangeKind` і клас `CatalogChangedEventArgs`, який містить ідентифікатор товару, тип операції, зміну кількості, залишок після операції та час події.

## Обробка подій

У `Program.cs` створюється обробник події, який виводить інформацію про зміни в консоль і записує її у файл `logs/app.log`.

Підписка на подію виконується за допомогою:

```csharp
service.Changed += OnCatalogChanged;
```

Відписка від події виконується за допомогою:

```csharp
service.Changed -= OnCatalogChanged;
```

Для підрахунку кількості подій також можна використати лямбда-вираз:

```csharp
int changes = 0;
service.Changed += (_, _) => changes++;
```

## Делегати Func та лямбда-вирази

Для пошуку товарів за заданою умовою використовується делегат `Func<Product, bool>`. Він дозволяє передавати умову пошуку як параметр методу.

Приклад пошуку товарів із залишком менше 20 одиниць:

```csharp
var products = service.Search(p => p.Quantity < 20);
```

## LINQ-звіти та відкладене виконання

Для формування звітів використовується LINQ. Клас `ReportService` реалізує фільтрацію товарів, сортування, групування за одиницями виміру, обчислення загальної статистики та вибірку товарів із найбільшими або найменшими залишками.

Доступні команди:

```bash
dotnet run --project src/Cli -- report-top
dotnet run --project src/Cli -- report-low
dotnet run --project src/Cli -- report-groups
dotnet run --project src/Cli -- report-sum
```

Для демонстрації додаткових можливостей LINQ реалізовано запитний синтаксис групування, метод розширення `TopBy`, а також об'єднання колекцій за допомогою `Join` і `GroupJoin`.

```bash
dotnet run --project src/Cli -- report-groups-query
dotnet run --project src/Cli -- report-top-extension
dotnet run --project src/Cli -- report-low-extension
dotnet run --project src/Cli -- report-join
dotnet run --project src/Cli -- report-groupjoin
```

Для демонстрації відкладеного виконання LINQ використовується запит, який вибирає товари із залишком менше 10 одиниць:

```csharp
var source = service.All().ToList();

var query = source.Where(p => p.Quantity < 10);

Console.WriteLine($"Кількість товарів: {query.Count()}");

source.Add(Product.Create(
    "tmp00001",
    "SKU-999",
    "Тестовий товар",
    "шт",
    3));

Console.WriteLine($"Після додавання: {query.Count()}");

var snapshot = query.ToList();

source.Clear();

Console.WriteLine($"Кількість у збереженому списку: {snapshot.Count}");
```

Відкладене виконання LINQ. Запит створюється за допомогою Where(), але фактично виконується лише під час звернення до його результату, наприклад через Count(). Перший виклик Count() підраховує товари, які відповідають умові на момент виконання запиту. Після додавання нового товару, що також відповідає умові, другий виклик Count() повертає більше значення, оскільки запит виконується повторно на оновленій колекції. Виклик ToList() створює окремий список результатів, який надалі не залежить від змін початкової колекції.

## Тестування

Для перевірки роботи застосунку використовуються автоматичні тести на основі тестового проєкту `Tests`.

Запуск усіх тестів із кореневої папки проєкту:

```bash
dotnet test
```

### Перевірка покриття коду

Для збору інформації про покриття тестами використовується Coverlet:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

Результат зберігається у файлі `coverage.cobertura.xml` у папці `TestResults`.

Для формування HTML-звіту можна використати ReportGenerator:

```bash
reportgenerator `
  -reports:"tests/Core.Tests/TestResults/**/coverage.cobertura.xml" `
  -targetdir:"coverage-report" `
  -reporttypes:Html
```

Після виконання команди звіт доступний у файлі `coverage-report/index.html`.

## Скасування асинхронного імпорту

Асинхронний і потоковий імпорт підтримують скасування через `CancellationToken`.

Для перевірки скасування потрібно запустити одну з команд:

```bash
dotnet run --project src/Cli -- import-async
```

або:

```bash
dotnet run --project src/Cli -- import-stream
```

Під час виконання імпорту натискання `Ctrl+C` надсилає запит на скасування. Програма обробляє `OperationCanceledException` і виводить повідомлення про скасування.

Також передбачено параметр `--timeout`, який встановлює обмеження часу виконання імпорту — 30 секунд:

```bash
dotnet run --project src/Cli -- import-async --timeout
dotnet run --project src/Cli -- import-stream --timeout
```

Для перевірки тайм-ауту можна тимчасово зменшити значення `CancelAfter()` у `Program.cs`. Невеликий тестовий файл може обробитися швидше, ніж спрацює тайм-аут.

## Конфігурація, шляхи та JSON

Для налаштування застосунку використовується `Microsoft.Extensions.Configuration`. Конфігурація завантажується з декількох джерел у такому порядку:

1. `appsettings.json` - основні параметри.
2. `appsettings.Development.json` - налаштування середовища розробки.
3. User Secrets - локальні конфіденційні значення.
4. Змінні середовища з префіксом `CROSSAPP_`.
5. Аргументи командного рядка.

Параметри сховища описані у класах `AppOptions` та `StorageOptions`. Повний шлях до файлу формується за допомогою `Path.Combine()` і `Path.GetFullPath()` відносно `AppContext.BaseDirectory`.

### Ключі конфігурації

| Ключ | Призначення |
|---|---|
| `EnvironmentName` | Назва середовища |
| `Storage:DataPath` | Каталог збереження даних |
| `Storage:FileName` | Назва JSON-файлу |
| `Logging:MinimumLevel` | Мінімальний рівень логування |
| `Warehouse:DefaultUnit` | Одиниця за замовчуванням |
| `Integration:ApiKey` | Навчальний секретний ключ |

### Профілі

- **Development** - середовище розробки з рівнем логування `Debug`.
- **Production** - робоче середовище з рівнем логування `Warning`.

### Змінні середовища

PowerShell:

```powershell
$env:CROSSAPP_DATA_PATH = "C:\CrossAppData"
$env:CROSSAPP_Storage__DataPath = "C:\CrossAppData"
```

Bash:

```bash
CROSSAPP_DATA_PATH=/tmp/CrossAppData
CROSSAPP_Storage__DataPath=/tmp/CrossAppData
```

Змінні середовища дозволяють перевизначати параметри без редагування конфігураційних файлів.

### User Secrets

Для локального збереження секретів використовується механізм .NET User Secrets:

```powershell
dotnet user-secrets init --project src/Cli
dotnet user-secrets set "Integration:ApiKey" "local-dev-key" --project src/Cli
dotnet user-secrets list --project src/Cli
```

Значення секретів зберігаються поза Git-репозиторієм. У програмі виводиться лише інформація про наявність ключа, без самого значення.

## HTTP API (Minimal API)

Поряд із `Cli` є друга точка входу - `src/Api`. Обидва проєкти використовують спільний `Core`, який не залежить від ASP.NET Core. Вихідний DTO - `ProductDto` (`Core/Dto`), вхідний - `SaveProductRequest` (`Api/Contracts`). Доменна сутність `Product` у JSON не віддається.

### Запуск

Порт зафіксовано: `http://localhost:5080` (`Properties/launchSettings.json`).

```bash
dotnet run --project src/Api --urls http://localhost:5080
```

- Scalar UI: `http://localhost:5080/scalar/v1`
- OpenAPI-документ: `http://localhost:5080/openapi/v1.json`
- Healthcheck: `http://localhost:5080/health`

OpenAPI і Scalar увімкнені лише в середовищі `Development`. У `Production` вони недоступні (404).

### Маршрути

| Метод | Шлях | Тіло | Коди відповіді |
|---|---|---|---|
| GET | `/api/products` | — | 200 |
| GET | `/api/products/low-stock?threshold=5` | — | 200, 400 |
| GET | `/api/products/{id}` | — | 200, 404 |
| POST | `/api/products` | `SaveProductRequest` | 201 (+`Location`), 400, 409 |
| PUT | `/api/products/{id}` | `SaveProductRequest` | 200, 400, 404, 409 |
| DELETE | `/api/products/{id}` | — | 204, 404 |

`SaveProductRequest`: `sku` (обов'язковий, до 32 символів), `name` (обов'язкова, до 200), `unit` (обов'язкова, до 20), `quantity` (≥ 0).

### Приклади curl

```bash
# створення -> 201 Created, Location: /api/products/<id>
curl -i -X POST http://localhost:5080/api/products \
  -H "Content-Type: application/json" \
  -d '{"sku":"A-100","name":"Цемент М400","unit":"мішок","quantity":40}'

# читання
curl -i http://localhost:5080/api/products/<id>

# заміна
curl -i -X PUT http://localhost:5080/api/products/<id> \
  -H "Content-Type: application/json" \
  -d '{"sku":"A-100","name":"Цемент М500","unit":"мішок","quantity":55}'

# видалення -> 204, наступний GET -> 404
curl -i -X DELETE http://localhost:5080/api/products/<id>

# помилка валідації -> 400
curl -i -X POST http://localhost:5080/api/products \
  -H "Content-Type: application/json" \
  -d '{"sku":"","name":"X","unit":"","quantity":-1}'
```

Відповідь 400 має формат `ValidationProblemDetails` (RFC 9457):

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Sku": ["Артикул обов'язковий, до 32 символів."],
    "Unit": ["Одиниця виміру обов'язкова, до 20 символів."],
    "Quantity": ["Кількість не може бути від'ємною."]
  }
}
```

Готові запити для VS / Rider / VS Code (REST Client) знаходяться у `src/Api/Api.http`.

### Обробка помилок

- `AddProblemDetails` + `UseExceptionHandler` + `ApiExceptionHandler`: клієнт ніколи не отримує stack trace чи текст внутрішнього винятку.
- Некоректний JSON, порожнє тіло, неправильний тип поля (`"quantity":"abc"`) → 400.
- `DomainException` → 409 Conflict; будь-яка неочікувана помилка → 500 без деталей.

### Час життя сервісів у DI

`AppDbContext` і `EfCatalogStore` зареєстровані як Scoped: кожен HTTP-запит отримує власний екземпляр контексту. `DbContext` не є потокобезпечним, тому спільний Singleton під паралельними запитами призводить до помилки «A second operation was started on this context». Сховище передається в обробники маршрутів параметром делегата (`ICatalogStore store`).

## База даних (EF Core + SQLite)

Дані зберігаються у файлі SQLite, який однаково працює у Windows, Linux і macOS. Окремий сервер БД не потрібен.

### Шари та залежності

```text
Api  ──>  Infrastructure  ──>  Core
 └────────────────────────────>
```

- `Core` містить доменну модель та інтерфейс `ICatalogStore` і не залежить від EF Core.
- `Infrastructure` залежить від `Core` та EF Core: моделі зберігання `ProductRow` і `BatchRow`, `AppDbContext`, `EfCatalogStore` і міграції.
- `Api` залежить від `Core` та `Infrastructure` і реєструє `EfCatalogStore` у `Program.cs`.

Маршрути, DTO та формат JSON не змінилися. `ProductRow` ↔ `Product` перетворюється через `Product.Create`, тому інваріанти домену діють і для даних з БД.

### Схема

| Таблиця | Поля |
|---|---|
| `Products` | `Id` (PK, до 32), `Sku` (унікальний, до 32), `Name` (до 200), `Unit` (до 20), `Quantity` |
| `Batches` | `Id` (PK, autoincrement), `ProductId` (FK → `Products.Id`, каскадне видалення), `Amount`, `ReceivedAt` |

Зв'язок 1:N: один товар має багато партій (`Batches`). `Quantity` - поточний залишок, `Batches` - журнал надходжень.

### Конфігурація

Рядок підключення задається ключем `ConnectionStrings:AppDb` у `src/Api/appsettings.json`:

```json
"ConnectionStrings": { "AppDb": "Data Source=data/app.db" }
```

Відносний шлях перетворюється на абсолютний від `ContentRootPath`, каталог створюється автоматично. Повний шлях виводиться в лог під час запуску (`SQLite БД: ...`). Значення можна перевизначити змінною середовища:

```bash
ConnectionStrings__AppDb="Data Source=/tmp/app.db"
```

### Міграції

Один раз встановіть інструмент: `dotnet tool install --global dotnet-ef --version "10.*"`.

```bash
# створити міграцію
dotnet ef migrations add <Назва> --project src/Infrastructure --startup-project src/Api

# застосувати міграції до БД
dotnet ef database update --project src/Infrastructure --startup-project src/Api

# переглянути міграції та SQL-скрипт
dotnet ef migrations list --project src/Infrastructure --startup-project src/Api
dotnet ef migrations script --project src/Infrastructure --startup-project src/Api
```

У середовищі `Development` міграції також застосовуються автоматично під час старту Api (`Database.Migrate()`). У `Production` схему оновлюють командою `dotnet ef database update`.

Файли міграцій та знімок моделі зберігаються в Git. Файл БД (`*.db`, `*.db-shm`, `*.db-wal`) додано до `.gitignore`, бо його можна відтворити з міграцій.

### Як скинути БД

Зупиніть Api, видаліть файл `app.db` (і `app.db-shm`, `app.db-wal`, якщо вони є) та застосуйте міграції заново:

```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api
```

Альтернатива: `dotnet ef database drop --project src/Infrastructure --startup-project src/Api`.

### Перегляд даних

```bash
sqlite3 <шлях до app.db> ".tables"
sqlite3 <шлях до app.db> "SELECT * FROM Products;"
```

Також можна відкрити файл у DB Browser for SQLite.

### Помилки

- `409 Conflict` - товар з таким артикулом уже існує (унікальний індекс `Sku`).
- `no such table: Products` - міграцію не застосовано або застосовано до іншого файлу БД; перевірте шлях у логу запуску.

## Web-клієнт (Blazor)

`src/Web` - другий клієнт того самого Api (поряд із `Cli`). Web не посилається на Core та Infrastructure і не містить рядка підключення до БД: він знає лише базову адресу Api, HTTP-маршрути та структуру JSON. Сервер лишається єдиним джерелом даних і місцем бізнес-правил; клієнтська валідація (`DataAnnotations`) - лише зручність для користувача.

### Режим Blazor і де виконується код

Обрано Blazor Web App з режимом Interactive Server (`@rendermode InteractiveServer` на сторінках). C#-код компонентів виконується на сервері Web; браузер отримує оновлення інтерфейсу через SignalR. Тому `HttpClient` викликає Api з сервера Web (server-to-server), і браузерний механізм CORS до цих викликів не застосовується.

### Запуск (два процеси)

```bash
# Термінал 1 — Api
dotnet run --project src/Api --urls http://localhost:5080

# Термінал 2 — Web
dotnet run --project src/Web --urls http://localhost:5090
```

| Застосунок | Порт | Адреса |
|---|---|---|
| Api | 5080 | `http://localhost:5080` (Scalar: `/scalar/v1`) |
| Web | 5090 | `http://localhost:5090/products` |

Спочатку запускайте Api, інакше список покаже «Api недоступний».

### Ключі конфігурації

| Файл | Ключ | Призначення |
|---|---|---|
| `src/Web/appsettings.json` | `Api:BaseUrl` | Базова адреса Api (`http://localhost:5080`) |
| `src/Api/appsettings.json` | `Cors:WebOrigin` | Origin, якому дозволено браузерні запити (`http://localhost:5090`) |

Значення можна перевизначити змінними середовища: `Api__BaseUrl`, `Cors__WebOrigin`. Адреси Api немає в `.razor`-файлах: клієнт реєструється через `AddHttpClient<ProductsApiClient>` з адресою з конфігурації.

### Сторінки та виклики Api

| Сторінка | Маршрут UI | Виклик Api | Коди відповіді |
|---|---|---|---|
| Список товарів | `/products` | `GET /api/products` | 200 |
| Створення | `/products/new` | `POST /api/products` | 201, 400, 409 |
| Редагування (завантаження) | `/products/{id}` | `GET /api/products/{id}` | 200, 404 |
| Редагування (збереження) | `/products/{id}` | `PUT /api/products/{id}` | 200, 400, 404, 409 |

### Обробка помилок у UI

- **Api недоступний** - повідомлення «Api недоступний. Перевірте, чи запущено src/Api.».
- **404** - «Запис не знайдено - можливо, його вже видалили.».
- **400** - словник `errors` з відповіді `ValidationProblem` показується біля відповідних полів форми.
- **409** - загальне повідомлення з `detail` (наприклад, дубльований артикул).

### CORS

У Api налаштовано політику CORS з origin з `Cors:WebOrigin` (`UseCors("web")` до маршрутів). Вона потрібна, якщо Api викликатиме браузерний клієнт з іншого origin (наприклад, Blazor WebAssembly): без політики браузер блокує відповідь. Для Interactive Server, де запит робить сервер Web, вона не потрібна. CORS не замінює автентифікацію та перевірку вхідних даних.

## Публікація

### Self-contained

```bash
dotnet publish src/Cli -c Release -r win-x64 --self-contained true
```

### Framework-dependent

```bash
dotnet publish src/Cli -c Release -r win-x64 --self-contained false
```

### Single-file

```bash
dotnet publish src/Cli -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

### Trimmed

```bash
dotnet publish src/Cli -c Release -r win-x64 --self-contained true -p:PublishTrimmed=true
```

- **Self-contained** - містить .NET Runtime, тому встановлення .NET не потрібне.
- **Framework-dependent** - не містить Runtime, тому на системі має бути встановлений сумісний .NET Runtime.

## Середовище

- Windows 11 x64
- Cli — .NET 10.0
- Core — .NET 8.0 та .NET 10.0
- Infrastructure — .NET 10.0, EF Core 10 + SQLite
- Мова програмування — C#
