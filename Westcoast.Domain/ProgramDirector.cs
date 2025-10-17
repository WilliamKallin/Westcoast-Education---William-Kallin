namespace Westcoast.Domain;

public class ProgramDirector : Teacher
{
    public DateTime HireDate { get; set; }

    public override string ToString()
    {
        return $"{FirstName} {LastName} - {Subject} | Anställd: {HireDate:d} ({Email})";
    }
}
