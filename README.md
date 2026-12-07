# FitnessClub — система тренировок и абонементов

[![CI](https://github.com/sawtebe/FitnessClub/actions/workflows/ci.yml/badge.svg)](https://github.com/sawtebe/FitnessClub/actions/workflows/ci.yml)

Курсовой проект: десктопное приложение для фитнес-клуба на **WPF + MVVM + Entity Framework Core + SQLite**.
Приложение ведёт клиентов, тренеров, расписание занятий и абонементы, показывает загрузку клуба и позволяет
записывать клиентов на тренировки.

## Скриншоты

| Главная | Клиенты |
| --- | --- |
| ![Главная](docs/dashboard.png) | ![Клиенты](docs/clients.png) |

| Тренеры | Расписание |
| --- | --- |
| ![Тренеры](docs/trainers.png) | ![Расписание](docs/workouts.png) |

## Возможности

- **Главная** — KPI клуба (клиенты, активные абонементы, занятия сегодня, выручка за месяц), ближайшие
  занятия, истекающие абонементы и загрузка по дням недели.
- **Клиенты** — поиск и фильтр по статусу абонемента, создание/редактирование/удаление, продажа
  абонемента с автоматическим расчётом даты окончания и стоимости, история покупок.
- **Тренеры** — поиск, карточка тренера, добавление/редактирование/удаление и список занятий с реальной
  занятостью групп.
- **Расписание** — календарь текущего месяца с переходом вперёд и назад, количеством занятий на каждом
  дне и таблицей выбранной даты. Создание/редактирование/удаление занятий, запись клиентов на занятие
  и отмена записи. При записи проверяются свободные места, дубликаты и действующий абонемент клиента
  на дату занятия.
- **Демо-данные** — при первом запуске создаются 6 клиентов, 6 абонементов, 6 занятий и 14 записей с
  датами относительно текущего дня. Это позволяет сразу увидеть все экраны в работе.

## Стек

- .NET 8, WPF (без WinForms)
- MVVM: `ObservableObject` (`INotifyPropertyChanged`), `RelayCommand : ICommand`, Data Binding, UserControl
- Entity Framework Core 8 + SQLite
- EF Core Migrations с автоматическим применением при старте приложения
- Локальный инструмент `dotnet-ef` 8.0.8 (`.config/dotnet-tools.json`)

## Запуск

1. Установить **.NET 8 SDK** и Visual Studio 2022 с нагрузкой «.NET desktop development» (или использовать CLI).
2. Восстановить локальные инструменты (нужно для команд `dotnet ef`):
   ```powershell
   dotnet tool restore
   ```
3. Запустить приложение:
   ```powershell
   dotnet run --project FitnessClub.csproj
   ```
   Либо открыть `FitnessClub.csproj` в Visual Studio и нажать F5.

При старте `App.OnStartup` вызывает `Database.Migrate()`: база `fitness.db` создаётся в корне проекта,
применяются все миграции и seed-данные (типы абонементов и тренеры). Если клиентов ещё нет, добавляются
демонстрационные данные. Отдельно создавать БД или выполнять SQL не нужно.

## Где лежит база

`fitness.db` в корне проекта — рядом с `FitnessClub.csproj`. Путь не зависит от текущего каталога,
поэтому и приложение, и `dotnet ef` работают с одним файлом. В опубликованной сборке, где `.csproj`
отсутствует, база создаётся рядом с исполняемым файлом.

Сбросить базу и получить чистый демо-набор:
```powershell
Remove-Item .\fitness.db* -ErrorAction SilentlyContinue
dotnet run --project FitnessClub.csproj
```

## Архитектура

```
FitnessClub/
  Models/          Client, Trainer, MembershipType, Membership, Workout, Booking
  Data/            AppDbContext, DesignTimeDbContextFactory, Repository<T>, UnitOfWork, DemoDataSeeder
  Migrations/      InitialCreate, AddMembershipPricePaid
  Mvvm/            ObservableObject, RelayCommand / RelayCommand<T>, PageViewModel, INavigationAware
  Patterns/        NavigationService (Singleton), MembershipFactory (Factory)
  Converters/      BoolToVisibility, InverseBoolToVisibility, EmptyStringToVisibility
  Resources/       Theme.xaml — цвета, стили карточек, кнопок, полей и таблиц
  ViewModels/      MainViewModel, DashboardViewModel, ClientsViewModel, TrainersViewModel, WorkoutsViewModel
  Views/           MainWindow, DashboardView, ClientsView, TrainersView, WorkoutsView, StatusBanner
  App.xaml         точка входа, глобальные ресурсы и культура ru-RU
```

### Переключение экранов и жизненный цикл

1. `MainViewModel` хранит `CurrentPage` и команду `NavigateCommand`.
2. `NavigationService` — Singleton, который по ключу создаёт нужную `PageViewModel`.
3. В `MainWindow.xaml` для каждой ViewModel объявлен `DataTemplate`; `ContentControl` с
   `Content="{Binding CurrentPage}"` сам подставляет нужный `UserControl`.
4. `PageViewModel` наследует `ObservableObject`, а страницы реализуют `INavigationAware`.
   При переходе `MainViewModel` вызывает `OnNavigatedTo()`, и ViewModel загружает свежие данные из БД.
5. Команды кнопок — `RelayCommand` / `RelayCommand<T>`; состояние `CanExecute` пересчитывается через
   `CommandManager.InvalidateRequerySuggested()`.

Такой подход разделяет навигацию, представление и загрузку данных: View не знает о DbContext, а ViewModel
не создаёт представления и не работает с элементами управления напрямую.

### Работа с EF Core

- `AppDbContext` содержит `DbSet`-ы и конфигурацию Fluent API (уникальный индекс записи, преобразование
  `decimal` в `double` для SQLite, seed-данные).
- `UnitOfWork` владеет экземпляром `AppDbContext` и выдаёт репозитории `Repository<T>`; ViewModels создают
  Unit of Work на одну операцию, загружают данные и сохраняют изменения.
- `DesignTimeDbContextFactory` позволяет выполнять `dotnet ef migrations add` и `database update` без
  запуска WPF-приложения.
- Миграции лежат в репозитории и применяются автоматически при старте. Ошибка миграции показывается
  пользователю и завершает приложение, а не оставляет его в нерабочем состоянии.

### Использованные паттерны

| Паттерн | Где используется |
| --- | --- |
| MVVM | Все экраны: View ↔ ViewModel через Binding и Command |
| Repository | `IRepository<T>` / `Repository<T>` над `DbSet` |
| Unit of Work | `UnitOfWork` — единый контекст и сохранение изменений |
| Singleton | `NavigationService` |
| Factory | `MembershipFactory` — расчёт даты окончания и стоимости абонемента |
| Command | `RelayCommand`, `RelayCommand<T>` |
| Observer | `ObservableObject`, `INotifyPropertyChanged` |

## Миграции

После изменения моделей:
```powershell
dotnet ef migrations add <ИмяМиграции>
```

Полезные команды:
```powershell
dotnet ef migrations list
dotnet ef database update
dotnet ef migrations has-pending-model-changes
```

Новая миграция применится автоматически при следующем запуске приложения. Файлы миграций нужно
коммитить — именно их применяет приложение.

## CI

GitHub Actions (`.github/workflows/ci.yml`) на каждый push и pull request в `main`:

- восстанавливает пакеты и локальный `dotnet-ef`;
- собирает проект в конфигурации Release;
- проверяет, что модель EF Core не расходится с последней миграцией;
- применяет миграции к чистой SQLite-базе и проверяет, что файл БД создан;
- публикует приложение и загружает артефакт сборки.

## Проверка перед защитой

1. Чистый клон, `dotnet tool restore`, `dotnet build`.
2. Удалить `fitness.db*` в корне проекта и запустить приложение — база должна создаться сама,
   а на главной появятся демо-данные.
3. Пройти по всем экранам: сверка KPI, поиск и фильтр клиентов, продажа абонемента, карточка тренера,
   создание занятия, запись клиента и отмена записи.
4. Убедиться, что при повторном запуске данные сохраняются (SQLite), а миграции не применяются повторно.
