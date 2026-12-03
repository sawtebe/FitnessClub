using FitnessClub.Models;
using FitnessClub.Patterns;

namespace FitnessClub.Data;

// Демонстрационные данные для первого запуска: клиенты, абонементы, расписание и записи
public static class DemoDataSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Clients.Any()) return;

        var types = db.MembershipTypes.ToDictionary(t => t.Id);
        var trainers = db.Trainers.ToDictionary(t => t.Id);
        if (types.Count < 4 || trainers.Count < 3) return;

        var today = DateTime.Today;

        using var tx = db.Database.BeginTransaction();

        var clients = new List<Client>
        {
            new() { FullName = "Смирнов Алексей", Phone = "+7 (912) 345-67-89", RegisteredAt = today.AddDays(-96) },
            new() { FullName = "Кузнецова Мария", Phone = "+7 (923) 456-78-90", RegisteredAt = today.AddDays(-74) },
            new() { FullName = "Попов Дмитрий", Phone = "+7 (934) 567-89-01", RegisteredAt = today.AddDays(-61) },
            new() { FullName = "Волкова Екатерина", Phone = "+7 (945) 678-90-12", RegisteredAt = today.AddDays(-48) },
            new() { FullName = "Соколов Иван", Phone = "+7 (956) 789-01-23", RegisteredAt = today.AddDays(-33) },
            new() { FullName = "Морозова Анна", Phone = "+7 (967) 890-12-34", RegisteredAt = today.AddDays(-12) }
        };
        db.Clients.AddRange(clients);
        db.SaveChanges();

        var memberships = new List<Membership>
        {
            MembershipFactory.Create(clients[0], types[2], today.AddDays(-28)),
            MembershipFactory.Create(clients[1], types[3], today.AddDays(-40)),
            MembershipFactory.Create(clients[2], types[4], today.AddDays(-100)),
            MembershipFactory.Create(clients[3], types[2], today.AddDays(-35)),
            MembershipFactory.Create(clients[4], types[1], today.AddDays(-2)),
            MembershipFactory.Create(clients[5], types[2], today)
        };
        db.Memberships.AddRange(memberships);
        db.SaveChanges();

        var workouts = new List<Workout>
        {
            new() { Title = "Утренняя йога", TrainerId = trainers[2].Id, StartTime = today.AddDays(-2).AddHours(18), Capacity = 10 },
            new() { Title = "Утренняя йога", TrainerId = trainers[2].Id, StartTime = today.AddHours(9), Capacity = 10 },
            new() { Title = "Функциональный тренинг", TrainerId = trainers[3].Id, StartTime = today.AddHours(18), Capacity = 12 },
            new() { Title = "Силовая тренировка", TrainerId = trainers[1].Id, StartTime = today.AddDays(1).AddHours(18).AddMinutes(30), Capacity = 10 },
            new() { Title = "Йога для начинающих", TrainerId = trainers[2].Id, StartTime = today.AddDays(2).AddHours(10), Capacity = 8 },
            new() { Title = "Кроссфит", TrainerId = trainers[3].Id, StartTime = today.AddDays(3).AddHours(19), Capacity = 15 }
        };
        db.Workouts.AddRange(workouts);
        db.SaveChanges();

        var bookings = new[]
        {
            new Booking { ClientId = clients[1].Id, WorkoutId = workouts[0].Id },
            new Booking { ClientId = clients[1].Id, WorkoutId = workouts[1].Id },
            new Booking { ClientId = clients[2].Id, WorkoutId = workouts[1].Id },
            new Booking { ClientId = clients[0].Id, WorkoutId = workouts[2].Id },
            new Booking { ClientId = clients[2].Id, WorkoutId = workouts[2].Id },
            new Booking { ClientId = clients[5].Id, WorkoutId = workouts[2].Id },
            new Booking { ClientId = clients[0].Id, WorkoutId = workouts[3].Id },
            new Booking { ClientId = clients[2].Id, WorkoutId = workouts[3].Id },
            new Booking { ClientId = clients[1].Id, WorkoutId = workouts[4].Id },
            new Booking { ClientId = clients[5].Id, WorkoutId = workouts[4].Id },
            new Booking { ClientId = clients[0].Id, WorkoutId = workouts[5].Id },
            new Booking { ClientId = clients[1].Id, WorkoutId = workouts[5].Id },
            new Booking { ClientId = clients[2].Id, WorkoutId = workouts[5].Id },
            new Booking { ClientId = clients[5].Id, WorkoutId = workouts[5].Id }
        };
        db.Bookings.AddRange(bookings);
        db.SaveChanges();

        tx.Commit();
    }
}
