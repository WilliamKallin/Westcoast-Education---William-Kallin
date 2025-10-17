using System.Reflection;
using System.Runtime.CompilerServices;

namespace Westcoast.Domain;

public class Course
{
    public string CourseNumber { get; set; } = "";
    public string Title { get; set; } = "";
    public int DurationWeeks { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Teacher ResponsibleTeacher { get; set; } = new();
    public List<Student> Students { get; set; } = [];
    public bool IsClassroomCourse { get; set; }


    public override string ToString()
    {
        var mode = IsClassroomCourse ? "Klassrum" : "Distans";
        return $"{CourseNumber} - {Title} ({DurationWeeks} veckor) " +
               $"Start: {StartDate:d} Slut: {EndDate:d} " +
               $"Typ: {mode} " +
               $"Lärare: {ResponsibleTeacher.FirstName} {ResponsibleTeacher.LastName}";
    }

    public void AddStudent(Student student)
    {
        if (HasStudent(student.StudentId))
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"Student {student.StudentId} är redan inskriven på {Title}.");
            Console.ResetColor();

            return;
        }

        Students.Add(student);

        // Console.ForegroundColor = ConsoleColor.Green;
        // Console.WriteLine($"Student {student.FirstName} lades till i kursen {Title}.");
        // Console.ResetColor();
    }

    public bool HasStudent(string studentId)
    {
        foreach (var s in Students)
        {
            if (s.StudentId == studentId)
            {
                return true;
            }
        }
        return false;
    }

    public void RemoveStudent(string studentId)
    {
        Student? found = null;

        foreach (var s in Students)
        {
            if (s.StudentId == studentId)
            {
                found = s;
                break;
            }
        }

        if (found is null)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Student {studentId} hittades inte i {Title}");
            Console.ResetColor();
            return;
        }

        Students.Remove(found);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Student {studentId} togs bort ifrån {Title}");
        Console.ResetColor();
    }

    public void SetResponsibleTeacher(Teacher teacher)
    {
        ResponsibleTeacher = teacher;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Ansvarig lärare för {Title} är nu {teacher.FirstName} {teacher.LastName}.");
        Console.ResetColor();
    }

    public void Reschedule(DateTime newStart, DateTime newEnd)
    {
        if (newEnd < newStart)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Slutdatum kan inte vara före startdatum.");
            Console.ResetColor();
            return;
        }

        StartDate = newStart;
        EndDate = newEnd;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Schemat för {Title} uppdaterat: Start {StartDate:d}, Slut {EndDate:d}");
    }

    public void ListStudents()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"Studenter inskrivna på {Title}:");

        if (Students.Count == 0)
        {
            Console.WriteLine("\t(Inga studenter är inskrivna ännu)");
            Console.ResetColor();
            return;
        }

        foreach (var s in Students)
        {
            Console.WriteLine("\t" + s.ToString());
        }

        Console.ResetColor();
    }

}
