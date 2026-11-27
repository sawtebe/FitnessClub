namespace FitnessClub.Models;

public class Booking
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    public int WorkoutId { get; set; }
    public Workout? Workout { get; set; }
}
