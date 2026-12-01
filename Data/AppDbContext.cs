using System.IO;
using FitnessClub.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Data;

public class AppDbContext : DbContext
{
    // Файл БД всегда лежит рядом со сборкой приложения, независимо от текущего каталога.
    // Путь одинаков и для запущенного приложения, и для команд dotnet ef.
    public static string DatabasePath => Path.Combine(
        Path.GetDirectoryName(typeof(AppDbContext).Assembly.Location)!, "fitness.db");

    public AppDbContext() { }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<MembershipType> MembershipTypes => Set<MembershipType>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnConfiguring(DbContextOptionsBuilder o)
    {
        if (!o.IsConfigured)
            o.UseSqlite($"Data Source={DatabasePath}");
    }

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Booking>().HasIndex(x => new { x.ClientId, x.WorkoutId }).IsUnique();
        b.Entity<MembershipType>().Property(x => x.Price).HasConversion<double>();
        b.Entity<Membership>().Property(x => x.PricePaid).HasConversion<double>();

        // Начальные данные (seed)
        b.Entity<MembershipType>().HasData(
            new MembershipType { Id = 1, Name = "Разовое посещение", DurationDays = 1, Price = 500 },
            new MembershipType { Id = 2, Name = "Месяц", DurationDays = 30, Price = 3000 },
            new MembershipType { Id = 3, Name = "Квартал", DurationDays = 90, Price = 8000 },
            new MembershipType { Id = 4, Name = "Год", DurationDays = 365, Price = 25000 });
        b.Entity<Trainer>().HasData(
            new Trainer { Id = 1, FullName = "Иванов Сергей", Specialization = "Силовые тренировки" },
            new Trainer { Id = 2, FullName = "Петрова Анна", Specialization = "Йога" },
            new Trainer { Id = 3, FullName = "Козлов Дмитрий", Specialization = "Кроссфит" });
    }
}
