using System.ComponentModel;
using System.Reflection.PortableExecutable;
using System.Xml.Serialization;
using Westcoast.Domain;
using Westcoast.Persistance;

namespace Westcoast.Client;

class Program
{
    static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("=======================================================================");
        Console.WriteLine("                          WESTCOAST EDUCATION");
        Console.WriteLine("=======================================================================");
        Console.ResetColor();


        var courses = new List<Course>();
        var students = new List<Student>();
        var teachers = new List<Teacher>();
        var directors = new List<ProgramDirector>();
        var admins = new List<Administrator>();


        var teacher = new Teacher
        {
            FirstName = "Michael",
            LastName = "Gustavsson",
            Email = "michael@westcoast.se",
            Phone = "031-654321",
            Subject = "C# och .NET"
        };


        var s1 = new Student
        {
            FirstName = "William",
            LastName = "Kallin",
            Email = "wkallin@gmail.com",
            Phone = "073-1234567",
            SocialId = "19390901-1337",
            Program = "Systemutveckling - Inriktning Säkerhet",
            StudentId = "ELV101"
        };

        var s2 = new Student
        {
            FirstName = "Max",
            LastName = "Verstappen",
            Email = "supermax@gmail.com",
            Phone = "070-5096887",
            SocialId = "970930-0101",
            Program = "Systemutveckling - Inriktning Säkerhet",
            StudentId = "ELV102"
        };

        var course = new Course
        {
            CourseNumber = "PC-89",
            Title = "Programmering med C#/.NET, grund ",
            DurationWeeks = 8,
            StartDate = new DateTime(2025, 8, 18),
            EndDate = new DateTime(2025, 10, 17),
            IsClassroomCourse = true,
            ResponsibleTeacher = teacher
        };

        var pd = new ProgramDirector
        {
            FirstName = "Michael",
            LastName = "Gustavsson",
            Email = "michael@westcoast.se",
            Phone = "031-654321",
            Subject = "Systemutvecklning - Inriktning Säkerhet",
            HireDate = new DateTime(1997, 9, 3)
        };

        var admin = new Administrator
        {
            FirstName = "Marie",
            LastName = "Roy Amossen",
            Email = "marie@westcoast.se",
            Phone = "036-999888777",
            Subject = "Administration",
            HireDate = new DateTime(2008, 3, 18)
        };

        // lwekfhwef



        static void DisplayCourseInfo(Course course)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("-----------------------------------------------------------------------");
            Console.WriteLine($" Kurs:       {course.Title} ({course.CourseNumber})");
            Console.WriteLine($" Lärare:     {course.ResponsibleTeacher.FirstName} {course.ResponsibleTeacher.LastName}");
            Console.WriteLine($" Period:     {course.StartDate:yyyy.MM.dd} -->  {course.EndDate:yyyy-MM-dd}");
            Console.WriteLine($" Varaktig:   {course.DurationWeeks} veckor");
            Console.WriteLine($" Typ:        {(course.IsClassroomCourse ? "Klassrum" : "Distans")}");
            Console.WriteLine($" Studenter:  {course.Students.Count}");
            Console.WriteLine("-----------------------------------------------------------------------");
            Console.ResetColor();
        }

        static void DisplayStudents(Course course)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\nInskrivna studenter ({course.Students.Count}):");

            if (course.Students.Count == 0)
            {
                Console.WriteLine("\t- Inga studenter registrerade ännu -");
            }
            else
            {
                foreach (var student in course.Students)
                {
                    Console.WriteLine($"\t{student.FirstName} {student.LastName}");
                }
            }

            Console.ResetColor();

        }



        // course.AddStudent(s1);
        course.AddStudent(s2);


        Console.WriteLine();
        DisplayCourseInfo(course);
        DisplayStudents(course);

        Console.WriteLine();
        teacher.AssignToCourse(course);
        teacher.ListResponsibilities();



        Console.WriteLine();
        var path = $"{Environment.CurrentDirectory}/Data/courses.json";
        Storage.WriteJson(path, [course]);
        Console.WriteLine($"\nKurser sparade till: {path}");

        Console.WriteLine();
        var loadedCourses = Storage.ReadJson(path);

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n Kurser upplästa ifrån JSON-fil:\n");
        foreach (var c in loadedCourses)
        {
            Console.WriteLine($" {c.Title} ({c.CourseNumber}) - Lärare: {c.ResponsibleTeacher.FirstName} {c.ResponsibleTeacher.LastName}");
        }
        Console.ResetColor();


        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("=======================================================================");
        Console.WriteLine("                          WESTCOAST EDUCATION");
        Console.WriteLine("=======================================================================");
        Console.ResetColor();

        //  =======================================================================================

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=== StudentFunktioner ===\n");
        Console.ResetColor();

        course.RemoveStudent(s1.StudentId);
        s1.Enroll(course);
        s1.ListMyCourses();
        s1.Leave(course);
        s1.ListMyCourses();

        //  =======================================================================================

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=== LärarFunktioner ===\n");
        Console.ResetColor();

        teacher.ListResponsibilities();
        teacher.UnassignFromCourse(course);
        teacher.ListResponsibilities();

        //  =======================================================================================

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=== Kursfunktioner ===\n");
        Console.ResetColor();

        course.Reschedule(new DateTime(2025, 10, 17), new DateTime(2025, 11, 17));
        course.ListStudents();

        //  =======================================================================================

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=== Programdirector/Admin ===\n");
        Console.ResetColor();

        Console.WriteLine(pd.ToString());
        Console.WriteLine(admin.ToString());


        //  =======================================================================================


    }
}

