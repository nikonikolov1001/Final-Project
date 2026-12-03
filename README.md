# SPORTLINE

Начална версия на дипломен онлайн магазин за спортни стоки с ASP.NET Core MVC на .NET 10, Razor Views, Bootstrap, EF Core Code First и SQL Server.

## Етап 1

Магазинът има отделни страници за обувки, облекло и екипировка, търсене в избраната категория и количка с избор на вариант и количество. Примерният каталог съдържа 10 продукта с 28 варианта.

Количката е в паметта на текущия процес и се изчиства при рестарт на сайта. Профили, роли, поръчки, промоции и служебно управление са планирани за следващите етапи.

[Документация](docs/Etap-1.md) · [Word файл](docs/Etap-1-Documentation.docx)

## Подредба на решението

```text
SportStore.sln
SportStore.Core/
  Data/          Чисти примерни данни за каталога
  Dtos/          Данни, връщани от услугите
  Models/        Петте обекта на каталога
  Services/      IProductCatalogService
SportStore.Infrastructure/
  Data/          ApplicationDbContext, инициализатор и миграции
  Services/      ProductCatalogService
SportStore.Web/
  Controllers/   MVC действия
  Models/        Модели за уеб интерфейса
  Views/         Razor изгледи
  wwwroot/       Стилове и изображения
  Program.cs     Настройки и свързване на услугите
SportStore.Tests/
  Проверки на основното поведение на каталога
```

`Core` няма зависимости към другите проекти или към EF Core. `Infrastructure` използва `Core`, а `Web` използва `Core` и `Infrastructure`. Контролерите получават `IProductCatalogService`; EF реализацията е в `Infrastructure`. Тестовият проект проверява тази реализация и поведението на контролерите.

Подредбата следва разделянето на проектите във [FootballLeagueManagement](https://github.com/nikonikolov1001/FootballLeagueManagement). Уеб частта на SPORTLINE остава MVC с Razor Views.

## Стартиране

Необходими са Visual Studio 2026 с ASP.NET and web development, .NET 10 SDK и SQL Server LocalDB.

Само при първа подготовка на компютъра създайте локалната инстанция:

```powershell
SqlLocalDB create SportlineStage1Basic -s
```

Изпълнете от папката на решението:

```powershell
dotnet restore SportStore.sln
dotnet run --project SportStore.Web -- --initialize-database
dotnet run --project SportStore.Web
```

Отворете `http://localhost:5158`. Във Visual Studio отворете `SportStore.sln` и задайте `SportStore.Web` като начален проект.

Инициализаторът прилага съществуващата миграция. При празна база зарежда целия примерен каталог. При съществуваща база добавя липсващите нови артикули и запазва наличните записи.

## База и проверки

Контекстът и миграциите са в `SportStore.Infrastructure/Data`. Моделите са в `SportStore.Core/Models`. Преместването между проектите запазва таблиците и идентификатора на миграцията `20261106190602_InitialCatalogue`.

```powershell
dotnet tool restore
dotnet ef migrations has-pending-model-changes --project SportStore.Infrastructure --startup-project SportStore.Web
dotnet test SportStore.sln
```

Началната SQL схема е и в `database/initial-schema.sql`. За примерните записи използвайте инициализатора. Малкият тестов набор проверява съществуващите функции; пълните тестове на поръчки, наличности и отстъпки се развиват в следващите етапи.

Кодът и документацията са публично достъпни за четене от дипломния консултант.
