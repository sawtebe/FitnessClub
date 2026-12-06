namespace FitnessClub.ViewModels;

public sealed class ParticipantItem
{
    public int BookingId { get; init; }
    public int ClientId { get; init; }
    public string FullName { get; init; } = "";
    public string Phone { get; init; } = "";
    public string Initials { get; init; } = "";
}
