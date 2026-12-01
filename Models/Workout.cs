namespace FitnessClub.Models;

public class Workout
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int TrainerId { get; set; }
    public Trainer? Trainer { get; set; }
    public DateTime StartTime { get; set; }
    public int Capacity { get; set; }
    public List<Booking> Bookings { get; set; } = new();

    public int BookedCount => Bookings.Count;
    public int FreeSeats => Math.Max(0, Capacity - BookedCount);
    public bool IsFull => BookedCount >= Capacity;
    public bool IsPast => StartTime < DateTime.Now;
    public double OccupancyPercent => Capacity <= 0 ? 0 : Math.Min(100, BookedCount * 100.0 / Capacity);

    public string TrainerName => Trainer?.FullName ?? "—";
    public string DateText => StartTime.ToString("dd.MM.yyyy");
    public string TimeText => StartTime.ToString("HH:mm");
    public string PlacesText => $"{BookedCount} / {Capacity}";
    public string StatusText => IsPast ? "Завершено" : IsFull ? "Мест нет" : "Открыта запись";
    public string Display => $"{StartTime:dd.MM HH:mm} — {Title} ({Trainer?.FullName}) [{Bookings.Count}/{Capacity}]";
}
