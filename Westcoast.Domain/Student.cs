using System.ComponentModel.DataAnnotations;

namespace Westcoast.Domain;

public class Student : Person
{
    public string StudentId { get; set; } = "";
    public string Program { get; set; } = "";
    public List<Course> Enrollments { get; set; } = new();

    internal static void Add(Student student)
    {
        throw new NotImplementedException();
    }

    public override string ToString()
    {
        return $"{FirstName} {LastName} ({StudentId}) - {Program}, {Email}, {Phone}";
    }

    public void Enroll(Course course)
    {
        foreach (var c in Enrollments)
        {
            if (c.CourseNumber == course.CourseNumber)
            {
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine($"{FirstName} är redan inskriven på {course.Title}.");
                Console.ResetColor();
                return;
            }
        }

        Enrollments.Add(course);

        course.AddStudent(this);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{FirstName} lades till på {course.Title}.");
        Console.ResetColor();
    }

    public void Leave(Course course)
    {
        Course? found = null;

        foreach (var c in Enrollments)
        {
            if (c.CourseNumber == course.CourseNumber)
            {
                found = c;
                break;
            }
        }

        if (found is null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{FirstName} är inte inte inskriven på {course.Title}");
            Console.ResetColor();
            return;
        }

        Enrollments.Remove(found);
        course.RemoveStudent(StudentId);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"{FirstName} lämnade {course.Title}.");
        Console.ResetColor();
    }

    public void ListMyCourses()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Kurser för {FirstName} {LastName}");

        if (Enrollments.Count == 0)
        {
            Console.WriteLine("\t(Inga kurser ännu)");
            Console.ResetColor();
            return;
        }

        foreach (var c in Enrollments)
        {
            Console.WriteLine("\t" + c.ToString());
        }

        Console.ResetColor();
    }
}
