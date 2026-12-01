namespace FitnessClub.Models;

public class Trainer
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Specialization { get; set; } = "";
    public List<Workout> Workouts { get; set; } = new();

    public int WorkoutsCount => Workouts.Count;

    public string Initials
    {
        get
        {
            var parts = FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "?";
            if (parts.Length == 1) return parts[0][..1].ToUpper();
            return $"{parts[0][0]}{parts[1][0]}".ToUpper();
        }
    }
}
