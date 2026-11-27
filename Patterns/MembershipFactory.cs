using FitnessClub.Models;
namespace FitnessClub.Patterns;

// Паттерн Factory: создание абонемента с правильными датами по его типу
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
            EndDate = s.AddDays(type.DurationDays)
        };
    }
}
