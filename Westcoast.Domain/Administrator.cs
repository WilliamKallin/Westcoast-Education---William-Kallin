namespace Westcoast.Domain;

public class Administrator : ProgramDirector
{
    public override string ToString()
    {
        return $"{FirstName} {LastName} - Admin | Anställd: {HireDate:d} ({Email})";
    }
}
