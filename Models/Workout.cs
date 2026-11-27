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
    public string Display => $"{StartTime:dd.MM HH:mm} — {Title} ({Trainer?.FullName}) [{Bookings.Count}/{Capacity}]";
}
