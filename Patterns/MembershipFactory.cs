using FitnessClub.Models;
namespace FitnessClub.Patterns;

// Паттерн Factory: создание абонемента с правильными датами и зафиксированной ценой
public static class MembershipFactory
{
    public static Membership Create(Client client, MembershipType type, DateTime? start = null)
    {
        var s = (start ?? DateTime.Today).Date;
        return new Membership
        {
            ClientId = client.Id,
            MembershipTypeId = type.Id,
            StartDate = s,
            EndDate = s.AddDays(Math.Max(0, type.DurationDays - 1)),
            PricePaid = type.Price
        };
    }
}
