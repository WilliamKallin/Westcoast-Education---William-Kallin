namespace Westcoast.Domain;

public class Person : IContactable
{
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string SocialId { get; set; } = "";
    public string Email { get; set; } = "";
    public Address Address { get; set; } = new();


    public override string ToString()
    {
        return $"{CreatedAt:d} {FirstName} {LastName} {Phone} {SocialId} | {Address}";
    }

    public string ContactSummary()
    {
        return $"{FirstName} {LastName} - {Email}, {Phone}";
    }
}
