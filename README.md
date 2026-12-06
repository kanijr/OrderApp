# OrderApp

Наскрізний проєкт з крос-платформного програмування.

Предметна область: Замовлення.

Сутності: Customer, Product, Order, OrderLine.

Призначення: оформлення замовлень і підрахунку їхніх сум.


### Вебклієнт (Blazor)

Проєкт src/Web реалізовано на Blazor Web App (.NET 10) у режимі Interactive Server. Код компонентів виконується на сервері Web, а взаємодія з браузером здійснюється через SignalR.

### Запуск

Термінал 1 - запуск API:

```bash
dotnet run --project src/Api --launch-profile http
```

Термінал 2 - запуск Web:

```bash
dotnet run --project src/Web --launch-profile http
```

### Міграції

Створення міграції:

```bash
dotnet ef migrations add InitialCreate --project src/Infrastructure --startup-project src/Api
```

Застосування міграцій:

```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api
```

### Скидання бази даних

Зупинити API, видалити `src/Api/data/app.db` і повторно застосувати міграції:

```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api
```

### Профілі

| Профіль | Рівень логування | Каталог даних |
|---|---|---|
| Production | Information | data |
| Development | Debug | data |

Відносний каталог даних визначається від `AppContext.BaseDirectory`, а не від поточного робочого каталогу.

### Ключі конфігурації

| Ключ | Змінна середовища | Значення за замовчуванням |
|---|---|---|
| EnvironmentName | CROSSAPP_EnvironmentName | Production |
| Storage:DataPath | CROSSAPP_Storage__DataPath | data |
| Storage:FileName | CROSSAPP_Storage__FileName | orders.json |
| Logging:MinimumLevel | CROSSAPP_Logging__MinimumLevel | Information |
| Orders:Currency | CROSSAPP_Orders__Currency | UAH |
| Integration:ApiKey | CROSSAPP_Integration__ApiKey | Не задано |

### User Secrets

```bash
dotnet user-secrets init --project src/Cli
dotnet user-secrets set "Integration:ApiKey" "local-dev-key" --project src/Cli
dotnet user-secrets list --project src/Cli
```

### Інваріанти доменої моделі

- Ідентифікатори замовлення, покупця й товару не можуть бути порожніми.
- Ім'я покупця та назва товару обов'язкові; email покупця необов'язковий.
- Ціна товару не може бути від'ємною, а кількість повинна бути більшою за нуль.
- Додавати товари можна лише до замовлення зі статусом `Draft`.
- Порожнє замовлення не можна підтвердити.
- Дозволені переходи станів: `Draft → Confirmed` і `Draft → Cancelled`. Повторні та інші переходи заборонені.
- Один покупець може мати не більше п'яти замовлень у статусі `Draft` одночасно. Після підтвердження або скасування чернетки можна створити нову через `OrderService`.


## Структура solution

```text
OrderApp/
├── OrderApp.slnx
├── README.md
├── .gitignore
├── tests/
│   ├── Api.Tests/
│   │   ├── Api.Tests.csproj
│   │   ├── OrderApiFactory.cs
│   │   └── OrderEndpointsTests.cs
│   └── Core.Tests/
│       ├── Core.Tests.csproj
│       ├── ImportTests.cs
│       ├── OrderServiceTests.cs
│       └── TestData.cs
└── src/
    ├── Api/
    │   ├── Api.csproj
    │   ├── Api.http
    │   ├── appsettings.Development.json
    │   ├── appsettings.json
    │   ├── Program.cs
    │   ├── Contracts/
    │   │   ├── OrderDto.cs
    │   │   ├── PageResults.cs
    │   │   └── SaveOrderRequest.cs
    │   ├── Endpoints/
    │   │   └── OrderEndpoints.cs
    │   ├── Exceptions/
    │   │   └── DomainExceptionHandler.cs
    │   ├── Validation/
    │   │   ├── SaveOrderLineRequestValidator.cs
    │   │   ├── SaveOrderRequestValidator.cs
    │   │   └── ValidationFilter.cs
    │   └── Properties/
    │       └── launchSettings.json
    ├── Core/
    │   ├── Core.csproj
    │   ├── DomainException.cs
    │   ├── EnvironmentInfo.cs
    │   ├── SampleData.cs
    │   ├── Abstractions/
    │   │   ├── IAsyncOrderStore.cs
    │   │   ├── INotificationSink.cs
    │   │   ├── IOrderLineImporter.cs
    │   │   └── IOrderStore.cs
    │   ├── Configuration/
    │   │   └── AppOptions.cs
    │   ├── Dto/
    │   │   ├── ProductDto.cs
    │   │   ├── CustomerDto.cs
    │   │   ├── MixedItemDto.cs
    │   │   ├── OrderDto.cs
    │   │   ├── OrderLineDto.cs
    │   │   └── ImportResult.cs
    │   ├── Domain/
    │   │   ├── Customer.cs
    │   │   ├── Order.cs
    │   │   ├── OrderLine.cs
    │   │   └── OrderStatus.cs
    │   ├── Events/
    │   │   ├── OrderChangedEvenArgs.cs
    │   │   └── OrderChangeKind.cs
    │   ├── Extensions/
    │   │   └── LinqExtensions.cs
    │   ├── Import/
    │   │   ├── ProductCsvImporter.cs
    │   │   ├── ProductJsonImporter.cs
    │   │   ├── MixedCsvImporter.cs
    │   │   └── DomainImporter.cs
    │   ├── Reports/
    │   │   ├── BenchmarkService.cs
    │   │   ├── CustomerOrderSummary.cs
    │   │   ├── CustomerTotalLine.cs
    │   │   ├── GroupSummary.cs
    │   │   ├── OrderReportLine.cs
    │   │   └── ReportService.cs
    │   ├── Services/
    │   │   ├── AsyncOrderService.cs
    │   │   └── OrderService.cs
    │   └── Storage/
    │       ├── AsyncInMemoryOrderStore.cs
    │       ├── CachingOrderStore.cs
    │       ├── FileOrderStore.cs
    │       ├── InMemoryOrderStore.cs
    │       ├── JsonOrderLineImporter.cs
    │       ├── OrderJsonSerializer.cs
    │       └── StoreFactory.cs
    └── Cli/
        ├── appsettings.Development.json
        ├── appsettings.json
        ├── Cli.csproj
        ├── Program.cs
        └── Notifications/
            ├── ConsoleSink.cs
            └── FileSink.cs
```

### Multi-targeting

Бібліотека Core збирається для двох цільових фреймворків:

- `net8.0`;
- `net10.0`.

## Середовище

.NET SDK 10.0, Windows 10 x64.

## Запуск

Збірка проєкту та приклади запуску (доступні команди: `report-top, report-expensive, report-sum, demo-deferred,demo-events, report-customers, report-top-orders, report-groups-query, report-benchmark`):

```bash
dotnet build
dotnet run --project src/Cli -- report-top
```


## Формати даних

### CSV

Файл `data/sample.csv` містить товари у форматі:

```text
P-001;Ноутбук Lenovo;29999.99
P-002;Миша Logitech;799.50
```

Формат полів:

```text
id;name;price
```

## Публікація

```bash
dotnet publish src/Cli -c Release -r win-x64 -f net10.0 --self-contained true
dotnet publish src/Cli -c Release -r win-x64 -f net10.0 --self-contained false
dotnet publish src/Cli -c Release -r linux-x64 -f net10.0 --self-contained true
```