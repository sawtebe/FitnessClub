# Фитнес-клуб: учёт тренировок и абонементов (WPF + MVVM + EF Core)

Курсовой проект: программный модуль «Электронная система тренировок и абонементов фитнес-клуба».

## Стек
- .NET 8, WPF (без WinForms)
- MVVM: `ObservableObject` (INotifyPropertyChanged), `RelayCommand : ICommand`, Data Binding, UserControl
- Entity Framework Core 8 + SQLite
- EF Core Migrations с автоприменением при старте приложения

## Запуск
1. Visual Studio 2022 с нагрузкой «.NET desktop development» (.NET 8 SDK) — открыть `FitnessClub.csproj`.
2. Восстановить локальные инструменты (нужно для команд `dotnet ef`):
   ```
   dotnet tool restore
   ```
3. Запустить проект (F5). При старте `App.OnStartup` вызывает `Database.Migrate()`:
   база `fitness.db` создаётся рядом со сборкой, применяются все миграции и seed-данные
   (типы абонементов и тренеры). Отдельно создавать БД или выполнять SQL не нужно.

## Работа с миграциями
Миграции лежат в папке `Migrations` и должны быть в репозитории — именно их применяет приложение.

После изменения моделей:
```
dotnet ef migrations add <ИмяМиграции>
```
Новая миграция применится автоматически при следующем запуске приложения.

Полезные команды:
```
dotnet ef migrations list
dotnet ef database update
```

## Где лежит база
`bin/Debug/net8.0-windows/fitness.db` — рядом со сборкой приложения.
Путь не зависит от текущего каталога, поэтому и приложение, и `dotnet ef` работают с одним файлом.
При необходимости файл БД можно удалить: при следующем запуске она создастся заново со всеми миграциями и seed-данными.

## Архитектура
- `Models` — Client, Trainer, MembershipType, Membership, Workout, Booking
- `Data` — `AppDbContext`, `DesignTimeDbContextFactory`, `Repository<T>`, `UnitOfWork`
- `Mvvm` — `ObservableObject` (INotifyPropertyChanged), `RelayCommand`
- `ViewModels` / `Views` — вся логика через Binding и Command, без code-behind
- `Patterns` — Singleton (`NavigationService`), Factory (`MembershipFactory`)
- `App.OnStartup` — автоматическое применение миграций

## Использованные паттерны
- Repository (`IRepository<T>` / `Repository<T>`)
- Unit of Work (`UnitOfWork`)
- Singleton (`NavigationService`)
- Factory (`MembershipFactory`)
- Command (`RelayCommand`)
- Observer (`ObservableObject`, INotifyPropertyChanged)
