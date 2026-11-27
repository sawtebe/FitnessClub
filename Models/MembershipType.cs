namespace FitnessClub.Models;

public class MembershipType
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int DurationDays { get; set; }
    public decimal Price { get; set; }
    public override string ToString() => $"{Name} ({Price:0} ₽)";
}
