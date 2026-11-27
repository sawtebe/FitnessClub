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
}
