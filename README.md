# Фитнес-клуб: учёт тренировок и абонементов (WPF + MVVM + EF Core)

## Запуск
1. Visual Studio 2022 с нагрузкой ".NET desktop development" (.NET 8 SDK), открыть FitnessClub.csproj.
2. Один раз создать миграцию (Package Manager Console или терминал в папке проекта):
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate
3. Запустить проект. При старте App.OnStartup вызывает Database.Migrate(): файл fitness.db создаётся сам,
   применяются все миграции и seed-данные. После изменения модели: dotnet ef migrations add <Имя>,
   при следующем запуске БД обновится автоматически.

## Архитектура
- Models: Client, Trainer, MembershipType, Membership, Workout, Booking
- Data: AppDbContext, Repository<T>, UnitOfWork
- Mvvm: ObservableObject (INotifyPropertyChanged), RelayCommand
- ViewModels / Views: вся логика через Binding и Command, без code-behind
- Паттерны: Repository, Unit of Work, Singleton (NavigationService), Factory (MembershipFactory), Command, Observer
