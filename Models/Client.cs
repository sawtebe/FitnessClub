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
        Memberships
            .Where(m => m.StartDate.Date <= DateTime.Today && m.EndDate.Date >= DateTime.Today)
            .OrderByDescending(m => m.EndDate)
            .FirstOrDefault();

    public bool HasActiveMembership => ActiveMembership != null;

    public override string ToString() => FullName;

    public string MembershipInfo => ActiveMembership is { } m
        ? $"{m.MembershipType?.Name ?? "Абонемент"} до {m.EndDate:dd.MM.yyyy}"
        : "нет абонемента";

    public string MembershipStatusText =>
        HasActiveMembership ? "Активен" : Memberships.Count > 0 ? "Истёк" : "Нет абонемента";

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
