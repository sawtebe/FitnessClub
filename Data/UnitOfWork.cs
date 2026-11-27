using FitnessClub.Models;
namespace FitnessClub.Data;

// Паттерн Unit of Work: один DbContext и одно сохранение на набор операций
public interface IUnitOfWork : IDisposable
{
    IRepository<Client> Clients { get; }
    IRepository<Trainer> Trainers { get; }
    IRepository<MembershipType> MembershipTypes { get; }
    IRepository<Membership> Memberships { get; }
    IRepository<Workout> Workouts { get; }
    IRepository<Booking> Bookings { get; }
    void Save();
}

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _ctx = new();
    public IRepository<Client> Clients { get; }
    public IRepository<Trainer> Trainers { get; }
    public IRepository<MembershipType> MembershipTypes { get; }
    public IRepository<Membership> Memberships { get; }
    public IRepository<Workout> Workouts { get; }
    public IRepository<Booking> Bookings { get; }

    public UnitOfWork()
    {
        Clients = new Repository<Client>(_ctx);
        Trainers = new Repository<Trainer>(_ctx);
        MembershipTypes = new Repository<MembershipType>(_ctx);
        Memberships = new Repository<Membership>(_ctx);
        Workouts = new Repository<Workout>(_ctx);
        Bookings = new Repository<Booking>(_ctx);
    }
    public void Save() => _ctx.SaveChanges();
    public void Dispose() => _ctx.Dispose();
}
