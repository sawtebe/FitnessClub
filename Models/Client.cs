namespace FitnessClub.Models;

public class Client
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public DateTime RegisteredAt { get; set; } = DateTime.Now;
    public List<Membership> Memberships { get; set; } = new();
    public List<Booking> Bookings { get; set; } = new();

    public Membership? ActiveMembership =>
        Memberships.OrderByDescending(m => m.EndDate).FirstOrDefault(m => m.EndDate >= DateTime.Today);
    public string MembershipInfo => ActiveMembership is { } m
        ? $"{m.MembershipType?.Name} до {m.EndDate:dd.MM.yyyy}" : "нет абонемента";
}
