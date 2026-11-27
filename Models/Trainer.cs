namespace FitnessClub.Models;

public class Trainer
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Specialization { get; set; } = "";
    public List<Workout> Workouts { get; set; } = new();
}
