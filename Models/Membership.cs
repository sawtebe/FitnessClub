namespace FitnessClub.Models;

public class Membership
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    public int MembershipTypeId { get; set; }
    public MembershipType? MembershipType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal PricePaid { get; set; }

    public bool IsActive => StartDate.Date <= DateTime.Today && EndDate.Date >= DateTime.Today;
    public bool IsExpired => EndDate.Date < DateTime.Today;
    public bool IsFuture => StartDate.Date > DateTime.Today;

    public string StatusText => IsActive ? "Действует" : IsExpired ? "Истёк" : "Не начался";
    public int DaysLeft => IsActive ? (EndDate.Date - DateTime.Today).Days : 0;

    public string PeriodText => $"{StartDate:dd.MM.yyyy} — {EndDate:dd.MM.yyyy}";
    public string ClientName => Client?.FullName ?? "";
    public string TypeName => MembershipType?.Name ?? "";
}
