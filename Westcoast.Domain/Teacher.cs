namespace Westcoast.Domain;

public class Teacher : Person
{
    public string Subject { get; set; } = "";
    public List<string> CoursesResponsibleFor { get; set; } = new();

    public override string ToString()
    {
        return $"{FirstName} {LastName} - {Subject} ({Email})";
    }

    public bool HasCourse(string courseNumber)
    {
        foreach (var c in CoursesResponsibleFor)
        {
            if (c == courseNumber)
            {
                return true;
            }
        }
        return false;
    }

    public void AssignToCourse(Course course)
    {

        if (HasCourse(course.CourseNumber))
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"{FirstName} är redan ansvarig för {course.CourseNumber}.");
            Console.ResetColor();
            return;
        }

        course.SetResponsibleTeacher(this);

        CoursesResponsibleFor.Add(course.CourseNumber);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{FirstName} {LastName} satt som ansvarig för {course.CourseNumber} - {course.Title}.");
        Console.ResetColor();
    }

    public void UnassignFromCourse(Course course)
    {
        string? found = null;

        foreach (var c in CoursesResponsibleFor)
        {
            if (c == course.CourseNumber)
            {
                found = c;
                break;
            }
        }

        if (found is null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{FirstName} är inte ansvarig för {course.CourseNumber}.");
            Console.ResetColor();
            return;
        }

        CoursesResponsibleFor.Remove(found);

    }

    public void ListResponsibilities()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Kurser {FirstName} {LastName} ansvarar för: ");

        if (CoursesResponsibleFor.Count == 0)
        {
            Console.WriteLine("\t(Inga kurser ännu)");
            Console.ResetColor();
            return;
        }

        foreach (var c in CoursesResponsibleFor)
        {
            Console.WriteLine("\t" + c);
        }

        Console.ResetColor();
    }
}
